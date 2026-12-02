using SecurityPortal.Domain;
using Microsoft.EntityFrameworkCore;

namespace SecurityPortal.Infrastructure;

public static class SeedData
{
    public static async Task InitializeAsync(PortalDbContext db, CancellationToken ct)
    {
        await db.Database.MigrateAsync(ct);
        if (await db.Organizations.AnyAsync(ct)) return;

        var now = DateTimeOffset.UtcNow;
        var romashkaId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var vectorId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        db.Organizations.AddRange(
            new Organization { Id = romashkaId, Name = "ООО Ромашка", CreatedAt = now },
            new Organization { Id = vectorId, Name = "АО Вектор", CreatedAt = now });
        db.ProtectedObjects.AddRange(
            new ProtectedObject { Id = Guid.Parse("11111111-1111-1111-1111-111111111112"), OrganizationId = romashkaId, Name = "Ромашка целиком", Kind = ObjectKind.WholeOrganization, CreatedAt = now },
            new ProtectedObject { Id = Guid.Parse("11111111-1111-1111-1111-111111111113"), OrganizationId = romashkaId, Name = "1С: Бухгалтерия", Kind = ObjectKind.InformationSystem, CreatedAt = now },
            new ProtectedObject { Id = Guid.Parse("22222222-2222-2222-2222-222222222223"), OrganizationId = vectorId, Name = "Головной офис", Kind = ObjectKind.Branch, CreatedAt = now });
        db.Users.AddRange(
            new User { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"), OrganizationId = romashkaId, ExternalSubject = "customer", FullName = "Иван Иванов", Email = "ivanov@romashka.test", Role = UserRole.Customer, CreatedAt = now },
            new User { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"), ExternalSubject = "operator", FullName = "Оператор", Email = "operator@portal.test", Role = UserRole.Operator, CreatedAt = now },
            new User { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3"), ExternalSubject = "admin", FullName = "Администратор", Email = "admin@portal.test", Role = UserRole.Administrator, CreatedAt = now });
        await db.SaveChangesAsync(ct);
    }
}
