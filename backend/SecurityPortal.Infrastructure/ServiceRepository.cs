using SecurityPortal.Application;
using SecurityPortal.Application.Ports;
using SecurityPortal.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace SecurityPortal.Infrastructure;

public class ServiceRepository(PortalDbContext db) : IServiceRepository
{
    public Task<ServiceOrder?> FindAsync(Guid id, CancellationToken ct) => db.Services
        .Include(x => x.Steps).Include(x => x.Comments).Include(x => x.Attachments)
        .AsSplitQuery().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<ServiceOrder>> ListByObjectAsync(Guid objectId, CancellationToken ct) =>
        await db.Services.AsNoTracking().Where(x => x.ProtectedObjectId == objectId)
            .OrderByDescending(x => x.CreatedAt).ToListAsync(ct);

    public async Task<IReadOnlyDictionary<Guid, int>> PendingCountsAsync(User user, CancellationToken ct)
    {
        var status = user.Role == UserRole.Customer
            ? new[] { ServiceStatus.AwaitingCustomerApproval }
            : new[] { ServiceStatus.Draft, ServiceStatus.ReturnedForRevision };
        var query = from service in db.Services.AsNoTracking()
                    join item in db.ProtectedObjects on service.ProtectedObjectId equals item.Id
                    where status.Contains(service.Status)
                    select new { service.ProtectedObjectId, item.OrganizationId };
        if (user.Role == UserRole.Customer) query = query.Where(x => x.OrganizationId == user.OrganizationId);
        var values = await query.GroupBy(x => x.ProtectedObjectId)
            .Select(x => new { ObjectId = x.Key, Count = x.Count() }).ToListAsync(ct);
        return values.ToDictionary(x => x.ObjectId, x => x.Count);
    }

    public Task<bool> HasActiveTypeAsync(Guid objectId, ServiceType type, CancellationToken ct) =>
        db.Services.AnyAsync(x => x.ProtectedObjectId == objectId && x.Type == type &&
            x.Status != ServiceStatus.Approved && x.Status != ServiceStatus.Rejected, ct);

    public async Task AddAsync(ServiceOrder service, CancellationToken ct)
    {
        db.Services.Add(service);
        await SaveAsync(ct);
    }

    public void AddStep(RoadMapStep step) => db.RoadMapSteps.Add(step);
    public void RemoveStep(RoadMapStep step) => db.RoadMapSteps.Remove(step);
    public void AddAttachment(ServiceAttachment attachment) => db.Attachments.Add(attachment);
    public void RemoveAttachment(ServiceAttachment attachment) => db.Attachments.Remove(attachment);
    public void AddComment(ServiceComment comment) => db.Comments.Add(comment);

    public async Task SaveAsync(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: "23505", ConstraintName: "IX_Services_ProtectedObjectId_Type" })
        {
            throw new PortalException(409, "service_already_active");
        }
    }
}
