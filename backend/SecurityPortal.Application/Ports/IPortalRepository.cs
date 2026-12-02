using SecurityPortal.Domain;

namespace SecurityPortal.Application.Ports;

public interface IPortalRepository
{
    Task<User?> FindUserAsync(string externalSubject, CancellationToken ct);
    Task SaveLocaleAsync(User user, CancellationToken ct);
    Task<IReadOnlyList<Organization>> ListOrganizationsAsync(CancellationToken ct);
    Task<Organization?> FindOrganizationAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<ProtectedObject>> ListObjectsAsync(Guid? organizationId, CancellationToken ct);
    Task<ProtectedObject?> FindObjectAsync(Guid id, CancellationToken ct);
    Task AddObjectAsync(ProtectedObject value, CancellationToken ct);
}
