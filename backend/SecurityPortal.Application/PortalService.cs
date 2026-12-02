using SecurityPortal.Domain;
using SecurityPortal.Application.Ports;

namespace SecurityPortal.Application;

public class PortalException(int status, string code) : Exception(code)
{
    public int Status { get; } = status;
    public string Code { get; } = code;
}

public class PortalService(IPortalRepository repository)
{
    public async Task<User> GetUserAsync(string subject, string tokenRole, CancellationToken ct)
    {
        var user = await repository.FindUserAsync(subject, ct)
            ?? throw new PortalException(403, "user_not_registered");
        if (!string.Equals(user.Role.ToString(), tokenRole, StringComparison.Ordinal))
            throw new PortalException(403, "role_mismatch");
        return user;
    }

    public async Task<User> ChangeLocaleAsync(User user, string locale, CancellationToken ct)
    {
        if (locale is not ("ru" or "en"))
            throw new PortalException(400, "invalid_locale");
        user.PreferredLocale = locale;
        await repository.SaveLocaleAsync(user, ct);
        return user;
    }

    public async Task<IReadOnlyList<Organization>> ListOrganizationsAsync(User user, CancellationToken ct)
    {
        if (user.Role != UserRole.Operator) throw new PortalException(403, "forbidden");
        return await repository.ListOrganizationsAsync(ct);
    }

    public async Task<Organization> GetOrganizationAsync(User user, Guid id, CancellationToken ct)
    {
        if (user.Role != UserRole.Operator && (user.Role != UserRole.Customer || user.OrganizationId != id))
            throw new PortalException(403, "forbidden");
        return await repository.FindOrganizationAsync(id, ct)
            ?? throw new PortalException(404, "organization_not_found");
    }

    public async Task<IReadOnlyList<ProtectedObject>> ListObjectsAsync(User user, CancellationToken ct)
    {
        if (user.Role == UserRole.Operator)
            return await repository.ListObjectsAsync(null, ct);
        if (user.Role == UserRole.Customer && user.OrganizationId is Guid organizationId)
            return await repository.ListObjectsAsync(organizationId, ct);
        throw new PortalException(403, "forbidden");
    }

    public async Task<IReadOnlyList<ProtectedObject>> ListOrganizationObjectsAsync(User user, Guid organizationId, CancellationToken ct)
    {
        if (user.Role != UserRole.Operator) throw new PortalException(403, "forbidden");
        if (await repository.FindOrganizationAsync(organizationId, ct) is null)
            throw new PortalException(404, "organization_not_found");
        return await repository.ListObjectsAsync(organizationId, ct);
    }

    public async Task<ProtectedObject> GetObjectAsync(User user, Guid id, CancellationToken ct)
    {
        if (user.Role is not (UserRole.Customer or UserRole.Operator))
            throw new PortalException(403, "forbidden");
        var value = await repository.FindObjectAsync(id, ct)
            ?? throw new PortalException(404, "object_not_found");
        if (user.Role == UserRole.Customer && user.OrganizationId != value.OrganizationId)
            throw new PortalException(403, "forbidden");
        return value;
    }

    public async Task<ProtectedObject> CreateObjectAsync(User user, string name, string kind, string? description, CancellationToken ct)
    {
        if (user.Role != UserRole.Customer || user.OrganizationId is not Guid organizationId)
            throw new PortalException(403, "forbidden");
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 300 || description?.Length > 2000)
            throw new PortalException(400, "invalid_object");
        if (!Enum.TryParse<ObjectKind>(kind, false, out var parsedKind) || !Enum.IsDefined(parsedKind))
            throw new PortalException(400, "invalid_object");
        var value = new ProtectedObject
        {
            Id = Guid.NewGuid(), OrganizationId = organizationId, Name = name.Trim(),
            Kind = parsedKind, Description = description?.Trim(), CreatedAt = DateTimeOffset.UtcNow
        };
        await repository.AddObjectAsync(value, ct);
        return value;
    }
}
