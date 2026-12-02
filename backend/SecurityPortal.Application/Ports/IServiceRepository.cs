using SecurityPortal.Domain;

namespace SecurityPortal.Application.Ports;

public interface IServiceRepository
{
    Task<ServiceOrder?> FindAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<ServiceOrder>> ListByObjectAsync(Guid objectId, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, int>> PendingCountsAsync(User user, CancellationToken ct);
    Task<bool> HasActiveTypeAsync(Guid objectId, ServiceType type, CancellationToken ct);
    Task AddAsync(ServiceOrder service, CancellationToken ct);
    void AddStep(RoadMapStep step);
    void RemoveStep(RoadMapStep step);
    void AddAttachment(ServiceAttachment attachment);
    void RemoveAttachment(ServiceAttachment attachment);
    void AddComment(ServiceComment comment);
    Task SaveAsync(CancellationToken ct);
}
