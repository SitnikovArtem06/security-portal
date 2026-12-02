using SecurityPortal.Application;
using SecurityPortal.Application.Ports;
using SecurityPortal.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SecurityPortal.Application.Tests;

[TestClass]
public class PortalServiceTests
{
    private static readonly Guid OwnOrganizationId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid OtherOrganizationId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [TestMethod]
    public async Task GetUser_RegisteredUserWithMatchingRole_ReturnsUser()
    {
        var user = NewUser(UserRole.Customer);
        var repository = new TestRepository { User = user };

        var result = await new PortalService(repository).GetUserAsync("customer", "Customer", CancellationToken.None);

        Assert.AreSame(user, result);
        Assert.AreEqual("customer", repository.LastSubject);
    }

    [TestMethod]
    public async Task GetUser_UnregisteredUser_IsForbidden()
    {
        var repository = new TestRepository();

        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).GetUserAsync("unknown", "Customer", CancellationToken.None));

        AssertError(error, 403, "user_not_registered");
    }

    [TestMethod]
    public async Task GetUser_TokenRoleDiffersFromStoredRole_IsForbidden()
    {
        var repository = new TestRepository { User = NewUser(UserRole.Customer) };

        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).GetUserAsync("customer", "Operator", CancellationToken.None));

        AssertError(error, 403, "role_mismatch");
    }

    [TestMethod]
    public async Task ChangeLocale_UnsupportedLocale_DoesNotSave()
    {
        var user = NewUser(UserRole.Customer);
        var repository = new TestRepository();

        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).ChangeLocaleAsync(user, "de", CancellationToken.None));

        AssertError(error, 400, "invalid_locale");
        Assert.AreEqual("ru", user.PreferredLocale);
        Assert.AreEqual(0, repository.SaveLocaleCalls);
    }

    [TestMethod]
    [DataRow("en")]
    [DataRow("ru")]
    public async Task ChangeLocale_SupportedLocale_SavesPreference(string locale)
    {
        var user = NewUser(UserRole.Customer);
        var repository = new TestRepository();

        var result = await new PortalService(repository).ChangeLocaleAsync(user, locale, CancellationToken.None);

        Assert.AreSame(user, result);
        Assert.AreEqual(locale, user.PreferredLocale);
        Assert.AreEqual(1, repository.SaveLocaleCalls);
    }

    [TestMethod]
    public async Task ListOrganizations_Operator_CanSeeOrganizations()
    {
        var organizations = new[] { NewOrganization(OwnOrganizationId), NewOrganization(OtherOrganizationId) };
        var repository = new TestRepository { Organizations = organizations };

        var result = await new PortalService(repository).ListOrganizationsAsync(NewUser(UserRole.Operator), CancellationToken.None);

        CollectionAssert.AreEqual(organizations, result.ToArray());
        Assert.AreEqual(1, repository.ListOrganizationsCalls);
    }

    [TestMethod]
    [DataRow(UserRole.Customer)]
    [DataRow(UserRole.Administrator)]
    public async Task ListOrganizations_NonOperator_IsForbidden(UserRole role)
    {
        var repository = new TestRepository();

        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).ListOrganizationsAsync(NewUser(role), CancellationToken.None));

        AssertError(error, 403, "forbidden");
        Assert.AreEqual(0, repository.ListOrganizationsCalls);
    }

    [TestMethod]
    public async Task GetOrganization_CustomerCanSeeOwnOrganization()
    {
        var organization = NewOrganization(OwnOrganizationId);
        var repository = new TestRepository { Organization = organization };

        var result = await new PortalService(repository).GetOrganizationAsync(
            NewUser(UserRole.Customer), OwnOrganizationId, CancellationToken.None);

        Assert.AreSame(organization, result);
        Assert.AreEqual(OwnOrganizationId, repository.LastOrganizationId);
    }

    [TestMethod]
    public async Task GetOrganization_OperatorCanSeeAnotherOrganization()
    {
        var organization = NewOrganization(OtherOrganizationId);
        var repository = new TestRepository { Organization = organization };

        var result = await new PortalService(repository).GetOrganizationAsync(
            NewUser(UserRole.Operator), OtherOrganizationId, CancellationToken.None);

        Assert.AreSame(organization, result);
        Assert.AreEqual(OtherOrganizationId, repository.LastOrganizationId);
    }

    [TestMethod]
    [DataRow(UserRole.Customer)]
    [DataRow(UserRole.Administrator)]
    public async Task GetOrganization_UnauthorizedRoleOrTenant_IsForbiddenBeforeLookup(UserRole role)
    {
        var repository = new TestRepository { Organization = NewOrganization(OtherOrganizationId) };

        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).GetOrganizationAsync(NewUser(role), OtherOrganizationId, CancellationToken.None));

        AssertError(error, 403, "forbidden");
        Assert.AreEqual(0, repository.FindOrganizationCalls);
    }

    [TestMethod]
    public async Task GetOrganization_AllowedButMissing_ReturnsNotFound()
    {
        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(new TestRepository()).GetOrganizationAsync(
                NewUser(UserRole.Operator), OtherOrganizationId, CancellationToken.None));

        AssertError(error, 404, "organization_not_found");
    }

    [TestMethod]
    public async Task ListObjects_Customer_RestrictsQueryToOwnOrganization()
    {
        var ownObject = NewObject(OwnOrganizationId);
        var repository = new TestRepository { Objects = [ownObject] };

        var result = await new PortalService(repository).ListObjectsAsync(NewUser(UserRole.Customer), CancellationToken.None);

        CollectionAssert.AreEqual(new[] { ownObject }, result.ToArray());
        Assert.AreEqual(OwnOrganizationId, repository.LastObjectOrganizationId);
    }

    [TestMethod]
    public async Task ListObjects_Operator_QueriesAllOrganizations()
    {
        var objects = new[] { NewObject(OwnOrganizationId), NewObject(OtherOrganizationId) };
        var repository = new TestRepository { Objects = objects };

        var result = await new PortalService(repository).ListObjectsAsync(NewUser(UserRole.Operator), CancellationToken.None);

        CollectionAssert.AreEqual(objects, result.ToArray());
        Assert.IsNull(repository.LastObjectOrganizationId);
        Assert.AreEqual(1, repository.ListObjectsCalls);
    }

    [TestMethod]
    public async Task ListObjects_CustomerWithoutOrganization_IsForbiddenBeforeLookup()
    {
        var repository = new TestRepository { Objects = [NewObject(OtherOrganizationId)] };
        var user = NewUser(UserRole.Customer);
        user.OrganizationId = null;

        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).ListObjectsAsync(user, CancellationToken.None));

        AssertError(error, 403, "forbidden");
        Assert.AreEqual(0, repository.ListObjectsCalls);
    }

    [TestMethod]
    public async Task ListObjects_Administrator_IsForbiddenBeforeLookup()
    {
        var repository = new TestRepository();

        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).ListObjectsAsync(NewUser(UserRole.Administrator), CancellationToken.None));

        AssertError(error, 403, "forbidden");
        Assert.AreEqual(0, repository.ListObjectsCalls);
    }

    [TestMethod]
    public async Task CreateObject_Customer_AssignsOwnOrganization()
    {
        var repository = new TestRepository();
        var result = await new PortalService(repository).CreateObjectAsync(
            NewUser(UserRole.Customer), "  Web site  ", "InformationSystem", "Test", CancellationToken.None);

        Assert.AreSame(result, repository.AddedObject);
        Assert.AreEqual(OwnOrganizationId, result.OrganizationId);
        Assert.AreEqual("Web site", result.Name);
        Assert.AreEqual(ObjectKind.InformationSystem, result.Kind);
    }

    [TestMethod]
    public async Task CreateObject_Operator_IsForbidden()
    {
        var repository = new TestRepository();
        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).CreateObjectAsync(
                NewUser(UserRole.Operator), "Web site", "InformationSystem", null, CancellationToken.None));

        AssertError(error, 403, "forbidden");
        Assert.IsNull(repository.AddedObject);
    }

    [TestMethod]
    public async Task CreateObject_InvalidKind_DoesNotSave()
    {
        var repository = new TestRepository();
        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).CreateObjectAsync(
                NewUser(UserRole.Customer), "Web site", "NotAType", null, CancellationToken.None));

        AssertError(error, 400, "invalid_object");
        Assert.IsNull(repository.AddedObject);
    }

    [TestMethod]
    public async Task GetObject_CustomerCannotReadForeignOrganization()
    {
        var repository = new TestRepository { Object = NewObject(OtherOrganizationId) };
        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).GetObjectAsync(
                NewUser(UserRole.Customer), repository.Object.Id, CancellationToken.None));

        AssertError(error, 403, "forbidden");
    }

    [TestMethod]
    public async Task ListOrganizationObjects_Customer_IsForbidden()
    {
        var repository = new TestRepository();
        var error = await Assert.ThrowsExactlyAsync<PortalException>(() =>
            new PortalService(repository).ListOrganizationObjectsAsync(
                NewUser(UserRole.Customer), OwnOrganizationId, CancellationToken.None));

        AssertError(error, 403, "forbidden");
        Assert.AreEqual(0, repository.ListObjectsCalls);
    }

    private static User NewUser(UserRole role) => new()
    {
        Id = Guid.NewGuid(),
        OrganizationId = role == UserRole.Customer ? OwnOrganizationId : null,
        ExternalSubject = "customer",
        FullName = "Test User",
        Email = "test@example.com",
        Role = role
    };

    private static Organization NewOrganization(Guid id) => new() { Id = id, Name = "Test Organization" };

    private static ProtectedObject NewObject(Guid organizationId) => new()
    {
        Id = Guid.NewGuid(),
        OrganizationId = organizationId,
        Name = "Test Object"
    };

    private static void AssertError(PortalException error, int status, string code)
    {
        Assert.AreEqual(status, error.Status);
        Assert.AreEqual(code, error.Code);
    }

    private class TestRepository : IPortalRepository
    {
        public User? User { get; set; }
        public Organization? Organization { get; set; }
        public ProtectedObject? Object { get; set; }
        public ProtectedObject? AddedObject { get; private set; }
        public IReadOnlyList<Organization> Organizations { get; set; } = [];
        public IReadOnlyList<ProtectedObject> Objects { get; set; } = [];
        public string? LastSubject { get; private set; }
        public Guid? LastOrganizationId { get; private set; }
        public Guid? LastObjectOrganizationId { get; private set; }
        public int SaveLocaleCalls { get; private set; }
        public int ListOrganizationsCalls { get; private set; }
        public int FindOrganizationCalls { get; private set; }
        public int ListObjectsCalls { get; private set; }

        public Task<User?> FindUserAsync(string externalSubject, CancellationToken ct)
        {
            LastSubject = externalSubject;
            return Task.FromResult(User);
        }

        public Task SaveLocaleAsync(User user, CancellationToken ct)
        {
            SaveLocaleCalls++;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Organization>> ListOrganizationsAsync(CancellationToken ct)
        {
            ListOrganizationsCalls++;
            return Task.FromResult(Organizations);
        }

        public Task<Organization?> FindOrganizationAsync(Guid id, CancellationToken ct)
        {
            FindOrganizationCalls++;
            LastOrganizationId = id;
            return Task.FromResult(Organization);
        }

        public Task<IReadOnlyList<ProtectedObject>> ListObjectsAsync(Guid? organizationId, CancellationToken ct)
        {
            ListObjectsCalls++;
            LastObjectOrganizationId = organizationId;
            return Task.FromResult(Objects);
        }

        public Task<ProtectedObject?> FindObjectAsync(Guid id, CancellationToken ct) =>
            Task.FromResult(Object);

        public Task AddObjectAsync(ProtectedObject value, CancellationToken ct)
        {
            AddedObject = value;
            return Task.CompletedTask;
        }
    }
}
