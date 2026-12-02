using SecurityPortal.Domain;

namespace SecurityPortal.Application;

public enum ServiceAction { SendToCustomer, Approve, ReturnForRevision, Reject }

public static class ServiceRules
{
    public static ServiceStatus NextStatus(ServiceOrder service, UserRole role, ServiceAction action,
        ServiceTypeDefinition definition, bool hasCurrentRoundComment, bool hasComment)
    {
        var targetRole = action == ServiceAction.SendToCustomer ? UserRole.Operator : UserRole.Customer;
        if (action == ServiceAction.Reject) targetRole = role;
        if (role is not (UserRole.Customer or UserRole.Operator) || role != targetRole)
            throw new PortalException(403, "forbidden");
        if (service.Status is ServiceStatus.Approved or ServiceStatus.Rejected)
            throw new PortalException(409, "invalid_transition");
        return action switch
        {
            ServiceAction.SendToCustomer when service.Status is (ServiceStatus.Draft or ServiceStatus.ReturnedForRevision)
                && (!definition.HasReport || service.Attachments.Count > 0)
                && (!definition.HasSteps || service.Steps.Count > 0) => ServiceStatus.AwaitingCustomerApproval,
            ServiceAction.Approve when service.Status == ServiceStatus.AwaitingCustomerApproval => ServiceStatus.Approved,
            ServiceAction.ReturnForRevision when service.Status == ServiceStatus.AwaitingCustomerApproval
                && (hasCurrentRoundComment || hasComment) => ServiceStatus.ReturnedForRevision,
            ServiceAction.Reject when hasComment => ServiceStatus.Rejected,
            _ => throw new PortalException(409, "invalid_transition")
        };
    }

    public static void EnsureOperatorCanEdit(ServiceOrder service, UserRole role)
    {
        if (role != UserRole.Operator) throw new PortalException(403, "forbidden");
        if (service.Status is not (ServiceStatus.Draft or ServiceStatus.ReturnedForRevision))
            throw new PortalException(409, "service_not_editable");
    }

    public static void ValidateSteps(IReadOnlyList<RoadMapStep> steps)
    {
        if (steps.Select(x => x.Id).Distinct().Count() != steps.Count ||
            steps.Select(x => x.Order).OrderBy(x => x).Where((x, i) => x != i + 1).Any())
            throw new PortalException(400, "invalid_step_order");
        var byId = steps.ToDictionary(x => x.Id);
        foreach (var step in steps)
            if (step.DependsOnStepId is Guid predecessor &&
                (!byId.ContainsKey(predecessor) || predecessor == step.Id))
                throw new PortalException(400, "invalid_step_dependency");
        foreach (var step in steps)
        {
            var visited = new HashSet<Guid>();
            var current = step;
            while (current.DependsOnStepId is Guid predecessor)
            {
                if (!visited.Add(predecessor)) throw new PortalException(400, "step_cycle");
                current = byId[predecessor];
            }
        }
        foreach (var step in steps)
            if (step.DependsOnStepId is Guid predecessor && byId[predecessor].Order >= step.Order)
                throw new PortalException(400, "invalid_step_order");
    }
}
