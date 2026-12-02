using SecurityPortal.Application;
using SecurityPortal.Application.Ports;
using SecurityPortal.Domain;
using Microsoft.EntityFrameworkCore;

namespace SecurityPortal.Infrastructure;

public class PortalRepository(PortalDbContext db) : IPortalRepository
{
    public Task<User?> FindUserAsync(string externalSubject, CancellationToken ct) =>
        db.Users.SingleOrDefaultAsync(x => x.ExternalSubject == externalSubject, ct);

    public Task SaveLocaleAsync(User user, CancellationToken ct) => db.SaveChangesAsync(ct);

    public async Task<IReadOnlyList<Organization>> ListOrganizationsAsync(CancellationToken ct) =>
        await db.Organizations.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct);

    public Task<Organization?> FindOrganizationAsync(Guid id, CancellationToken ct) =>
        db.Organizations.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<ProtectedObject>> ListObjectsAsync(Guid? organizationId, CancellationToken ct) =>
        await db.ProtectedObjects.AsNoTracking()
            .Where(x => organizationId == null || x.OrganizationId == organizationId)
            .OrderBy(x => x.Name).ToListAsync(ct);

    public Task<ProtectedObject?> FindObjectAsync(Guid id, CancellationToken ct) =>
        db.ProtectedObjects.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddObjectAsync(ProtectedObject value, CancellationToken ct)
    {
        db.ProtectedObjects.Add(value);
        await db.SaveChangesAsync(ct);
    }
}
