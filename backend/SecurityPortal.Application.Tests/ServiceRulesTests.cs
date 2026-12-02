using SecurityPortal.Application;
using SecurityPortal.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SecurityPortal.Application.Tests;

[TestClass]
public class ServiceRulesTests
{
    private static readonly ServiceTypeDefinition Audit = new()
    {
        Type = "Audit", Title = Text(), Description = Text(), HasReport = true,
        HasSteps = false, HasLinks = false, HasImplementationTable = false,
        HasBudget = false, IsAvailable = true
    };
    private static readonly ServiceTypeDefinition RoadMap = new()
    {
        Type = "RoadMap", Title = Text(), Description = Text(), HasReport = false,
        HasSteps = true, HasLinks = false, HasImplementationTable = false,
        HasBudget = true, IsAvailable = true
    };

    [TestMethod]
    public void Audit_SendRequiresReport()
    {
        var service = Order(ServiceStatus.Draft);
        AssertCode("invalid_transition", () => ServiceRules.NextStatus(service, UserRole.Operator,
            ServiceAction.SendToCustomer, Audit, false, false));
        service.Attachments.Add(new ServiceAttachment
        {
            Id = Guid.NewGuid(), ServiceId = service.Id, FileName = "report.pdf",
            ContentType = "application/pdf", SizeBytes = 5, StoragePath = "key",
            UploadedByUserId = Guid.NewGuid()
        });
        Assert.AreEqual(ServiceStatus.AwaitingCustomerApproval, ServiceRules.NextStatus(service,
            UserRole.Operator, ServiceAction.SendToCustomer, Audit, false, false));
    }

    [TestMethod]
    public void RoadMap_SendRequiresStep()
    {
        var service = Order(ServiceStatus.Draft);
        AssertCode("invalid_transition", () => ServiceRules.NextStatus(service, UserRole.Operator,
            ServiceAction.SendToCustomer, RoadMap, false, false));
        service.Steps.Add(Step(1));
        Assert.AreEqual(ServiceStatus.AwaitingCustomerApproval, ServiceRules.NextStatus(service,
            UserRole.Operator, ServiceAction.SendToCustomer, RoadMap, false, false));
    }

    [TestMethod]
    public void ApprovalAndReturn_OnlyFromAwaiting()
    {
        var service = Order(ServiceStatus.AwaitingCustomerApproval);
        Assert.AreEqual(ServiceStatus.Approved, ServiceRules.NextStatus(service, UserRole.Customer,
            ServiceAction.Approve, RoadMap, false, false));
        AssertCode("invalid_transition", () => ServiceRules.NextStatus(service, UserRole.Customer,
            ServiceAction.ReturnForRevision, RoadMap, false, false));
        Assert.AreEqual(ServiceStatus.ReturnedForRevision, ServiceRules.NextStatus(service, UserRole.Customer,
            ServiceAction.ReturnForRevision, RoadMap, true, false));
        service.Status = ServiceStatus.Draft;
        AssertCode("invalid_transition", () => ServiceRules.NextStatus(service, UserRole.Customer,
            ServiceAction.Approve, RoadMap, false, false));
    }

    [TestMethod]
    public void Rejection_RequiresCommentAndNonfinalStatus()
    {
        var service = Order(ServiceStatus.Draft);
        AssertCode("invalid_transition", () => ServiceRules.NextStatus(service, UserRole.Operator,
            ServiceAction.Reject, Audit, false, false));
        Assert.AreEqual(ServiceStatus.Rejected, ServiceRules.NextStatus(service, UserRole.Operator,
            ServiceAction.Reject, Audit, false, true));
        service.Status = ServiceStatus.Approved;
        AssertCode("invalid_transition", () => ServiceRules.NextStatus(service, UserRole.Customer,
            ServiceAction.Reject, Audit, false, true));
    }

    [TestMethod]
    public void WrongRole_IsForbidden()
    {
        var service = Order(ServiceStatus.AwaitingCustomerApproval);
        AssertCode("forbidden", () => ServiceRules.NextStatus(service, UserRole.Operator,
            ServiceAction.Approve, RoadMap, false, false));
        service.Status = ServiceStatus.Draft;
        AssertCode("forbidden", () => ServiceRules.NextStatus(service, UserRole.Customer,
            ServiceAction.SendToCustomer, RoadMap, false, false));
    }

    [TestMethod]
    public void Edit_OnlyOperatorOnOperatorSide()
    {
        var service = Order(ServiceStatus.ReturnedForRevision);
        ServiceRules.EnsureOperatorCanEdit(service, UserRole.Operator);
        AssertCode("forbidden", () => ServiceRules.EnsureOperatorCanEdit(service, UserRole.Customer));
        service.Status = ServiceStatus.AwaitingCustomerApproval;
        AssertCode("service_not_editable", () => ServiceRules.EnsureOperatorCanEdit(service, UserRole.Operator));
    }

    [TestMethod]
    public void Dependencies_RejectCycle()
    {
        var a = Step(1); var b = Step(2); var c = Step(3);
        a.DependsOnStepId = c.Id; b.DependsOnStepId = a.Id; c.DependsOnStepId = b.Id;
        AssertCode("step_cycle", () => ServiceRules.ValidateSteps([a, b, c]));
    }

    [TestMethod]
    public void Dependencies_RejectPrerequisiteAfterDependent()
    {
        var a = Step(1); var b = Step(2);
        a.DependsOnStepId = b.Id;
        AssertCode("invalid_step_order", () => ServiceRules.ValidateSteps([a, b]));
    }

    [TestMethod]
    public void Dependencies_RejectUnknownAndSelf()
    {
        var a = Step(1);
        a.DependsOnStepId = a.Id;
        AssertCode("invalid_step_dependency", () => ServiceRules.ValidateSteps([a]));
        a.DependsOnStepId = Guid.NewGuid();
        AssertCode("invalid_step_dependency", () => ServiceRules.ValidateSteps([a]));
    }

    [TestMethod]
    public void Dependencies_AllowOrderedChain()
    {
        var a = Step(1); var b = Step(2); var c = Step(3);
        b.DependsOnStepId = a.Id; c.DependsOnStepId = b.Id;
        ServiceRules.ValidateSteps([a, b, c]);
    }

    private static ServiceOrder Order(ServiceStatus status) => new()
    {
        Id = Guid.NewGuid(), ProtectedObjectId = Guid.NewGuid(), Type = ServiceType.Audit,
        Status = status, OrderedByUserId = Guid.NewGuid()
    };
    private static RoadMapStep Step(int order) => new()
    {
        Id = Guid.NewGuid(), ServiceId = Guid.NewGuid(), StepCode = $"step-{order}", Order = order
    };
    private static Dictionary<string, string> Text() => new() { ["ru"] = "Тест" };
    private static void AssertCode(string code, Action action) =>
        Assert.AreEqual(code, Assert.ThrowsExactly<PortalException>(action).Code);
}
