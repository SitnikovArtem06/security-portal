using SecurityPortal.Domain;
using SecurityPortal.Application.Ports;

namespace SecurityPortal.Application;

public class ServiceOrderService(PortalService portal, IServiceRepository repository,
    IAssessmentRepository assessments, SecurityCatalog catalog, IAttachmentStorage storage)
{
    public IReadOnlyList<ServiceTypeDefinition> GetTypes(User user)
    {
        EnsureParticipant(user);
        return catalog.ServiceTypes;
    }

    public IReadOnlyList<RoadMapStepDefinition> GetStepCatalog(User user)
    {
        EnsureParticipant(user);
        return catalog.RoadMapSteps;
    }

    public async Task<IReadOnlyList<ServiceOrder>> ListAsync(User user, Guid objectId, CancellationToken ct)
    {
        await portal.GetObjectAsync(user, objectId, ct);
        return await repository.ListByObjectAsync(objectId, ct);
    }

    public async Task<IReadOnlyDictionary<Guid, int>> PendingCountsAsync(User user, CancellationToken ct)
    {
        EnsureParticipant(user);
        return await repository.PendingCountsAsync(user, ct);
    }

    public async Task<ServiceOrder> GetAsync(User user, Guid id, CancellationToken ct)
    {
        EnsureParticipant(user);
        var service = await repository.FindAsync(id, ct) ?? throw new PortalException(404, "service_not_found");
        await portal.GetObjectAsync(user, service.ProtectedObjectId, ct);
        return service;
    }

    public async Task<ServiceOrder> OrderAsync(User user, Guid objectId, string typeCode, CancellationToken ct)
    {
        if (user.Role != UserRole.Customer) throw new PortalException(403, "forbidden");
        await portal.GetObjectAsync(user, objectId, ct);
        var definition = catalog.ServiceTypes.FirstOrDefault(x => x.Type == typeCode && x.IsAvailable);
        if (definition is null || !Enum.TryParse<ServiceType>(typeCode, out var type))
            throw new PortalException(400, "service_unavailable");
        if ((await assessments.LoadAssessmentAsync(objectId, ct)).Submission is null)
            throw new PortalException(409, "assessment_required");
        if (await repository.HasActiveTypeAsync(objectId, type, ct))
            throw new PortalException(409, "service_already_active");
        var now = DateTimeOffset.UtcNow;
        var service = new ServiceOrder
        {
            Id = Guid.NewGuid(), ProtectedObjectId = objectId, Type = type, Status = ServiceStatus.Draft,
            OrderedByUserId = user.Id, CreatedAt = now, UpdatedAt = now
        };
        await repository.AddAsync(service, ct);
        return service;
    }

    public async Task<ServiceOrder> TransitionAsync(User user, Guid id, ServiceAction action, string? comment, CancellationToken ct)
    {
        var service = await GetAsync(user, id, ct);
        var definition = Definition(service);
        var cleaned = comment?.Trim();
        if (cleaned?.Length > 4000) throw new PortalException(400, "invalid_comment");
        var currentRoundComment = service.Comments.Any(x => x.AuthorUserId == user.Id && x.CreatedAt >= service.UpdatedAt);
        var next = ServiceRules.NextStatus(service, user.Role, action, definition,
            currentRoundComment, !string.IsNullOrWhiteSpace(cleaned));
        if (!string.IsNullOrWhiteSpace(cleaned)) AddComment(service, user, cleaned, null);
        service.Status = next;
        service.UpdatedAt = DateTimeOffset.UtcNow;
        await repository.SaveAsync(ct);
        return service;
    }

    public async Task<ServiceComment> CommentAsync(User user, Guid id, Guid? stepId, string text, CancellationToken ct)
    {
        var service = await GetAsync(user, id, ct);
        if (service.Status is ServiceStatus.Approved or ServiceStatus.Rejected)
            throw new PortalException(409, "service_not_editable");
        if (string.IsNullOrWhiteSpace(text) || text.Trim().Length > 4000)
            throw new PortalException(400, "invalid_comment");
        if (stepId is not null && service.Steps.All(x => x.Id != stepId))
            throw new PortalException(400, "step_not_found");
        var value = AddComment(service, user, text.Trim(), stepId);
        await repository.SaveAsync(ct);
        return value;
    }

    public async Task<ServiceOrder> SetBudgetAsync(User user, Guid id, decimal? budget, CancellationToken ct)
    {
        var service = await GetAsync(user, id, ct);
        if (user.Role != UserRole.Customer) throw new PortalException(403, "forbidden");
        if (!Definition(service).HasBudget || service.Status is ServiceStatus.Approved or ServiceStatus.Rejected)
            throw new PortalException(409, "service_not_editable");
        if (budget is < 0 or > 999999999999m) throw new PortalException(400, "invalid_budget");
        service.BudgetLimit = budget;
        await repository.SaveAsync(ct);
        return service;
    }

    public async Task<ServiceOrder> AddStepAsync(User user, Guid id, string code, CancellationToken ct)
    {
        var service = await EditableStepsAsync(user, id, ct);
        var definition = catalog.RoadMapSteps.FirstOrDefault(x => x.Code == code)
            ?? throw new PortalException(400, "step_not_found");
        var step = new RoadMapStep
        {
            Id = Guid.NewGuid(), ServiceId = id, StepCode = code,
            EstimatedCost = definition.EstimatedCost, Order = service.Steps.Count + 1
        };
        service.Steps.Add(step);
        repository.AddStep(step);
        service.UpdatedAt = DateTimeOffset.UtcNow;
        await repository.SaveAsync(ct);
        return service;
    }

    public async Task<ServiceOrder> UpdateStepAsync(User user, Guid id, Guid stepId,
        decimal cost, Guid? dependsOnStepId, CancellationToken ct)
    {
        var service = await EditableStepsAsync(user, id, ct);
        var step = service.Steps.FirstOrDefault(x => x.Id == stepId) ?? throw new PortalException(404, "step_not_found");
        if (cost < 0 || cost > 999999999999m) throw new PortalException(400, "invalid_step_cost");
        var oldCost = step.EstimatedCost;
        var oldDependency = step.DependsOnStepId;
        step.EstimatedCost = cost;
        step.DependsOnStepId = dependsOnStepId;
        try { ServiceRules.ValidateSteps(service.Steps); }
        catch { step.EstimatedCost = oldCost; step.DependsOnStepId = oldDependency; throw; }
        service.UpdatedAt = DateTimeOffset.UtcNow;
        await repository.SaveAsync(ct);
        return service;
    }

    public async Task<ServiceOrder> ReorderAsync(User user, Guid id, IReadOnlyList<Guid>? stepIds, CancellationToken ct)
    {
        var service = await EditableStepsAsync(user, id, ct);
        if (stepIds is null || stepIds.Count != service.Steps.Count || stepIds.Distinct().Count() != stepIds.Count ||
            stepIds.Any(x => service.Steps.All(step => step.Id != x)))
            throw new PortalException(400, "invalid_step_order");
        var previous = service.Steps.ToDictionary(x => x.Id, x => x.Order);
        var ordered = stepIds.ToList();
        foreach (var step in service.Steps) step.Order = ordered.IndexOf(step.Id) + 1;
        try { ServiceRules.ValidateSteps(service.Steps); }
        catch { foreach (var step in service.Steps) step.Order = previous[step.Id]; throw; }
        service.UpdatedAt = DateTimeOffset.UtcNow;
        await repository.SaveAsync(ct);
        return service;
    }

    public async Task<ServiceOrder> DeleteStepAsync(User user, Guid id, Guid stepId, CancellationToken ct)
    {
        var service = await EditableStepsAsync(user, id, ct);
        var step = service.Steps.FirstOrDefault(x => x.Id == stepId) ?? throw new PortalException(404, "step_not_found");
        foreach (var dependent in service.Steps.Where(x => x.DependsOnStepId == stepId)) dependent.DependsOnStepId = null;
        foreach (var comment in service.Comments.Where(x => x.StepId == stepId)) comment.StepId = null;
        service.Steps.Remove(step);
        repository.RemoveStep(step);
        foreach (var remaining in service.Steps.OrderBy(x => x.Order).Select((x, index) => (Step: x, Order: index + 1)))
            remaining.Step.Order = remaining.Order;
        service.UpdatedAt = DateTimeOffset.UtcNow;
        await repository.SaveAsync(ct);
        return service;
    }

    public async Task<ServiceAttachment> UploadAsync(User user, Guid id, string fileName,
        string base64Content, CancellationToken ct)
    {
        var service = await GetAsync(user, id, ct);
        ServiceRules.EnsureOperatorCanEdit(service, user.Role);
        if (!Definition(service).HasReport) throw new PortalException(409, "report_not_supported");
        if (string.IsNullOrWhiteSpace(fileName) || fileName.Contains('/') || fileName.Contains('\\') ||
            fileName != Path.GetFileName(fileName) || fileName.Length > 255)
            throw new PortalException(400, "invalid_attachment");
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (extension is not (".pdf" or ".docx" or ".xlsx" or ".zip"))
            throw new PortalException(400, "invalid_attachment");
        if (string.IsNullOrWhiteSpace(base64Content) || base64Content.Length > 28 * 1024 * 1024)
            throw new PortalException(400, "invalid_attachment");
        byte[] content;
        try { content = Convert.FromBase64String(base64Content); }
        catch (FormatException) { throw new PortalException(400, "invalid_attachment"); }
        if (content.Length == 0 || content.Length > 20 * 1024 * 1024)
            throw new PortalException(400, "invalid_attachment");
        var contentType = extension switch
        {
            ".pdf" => "application/pdf",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            _ => "application/zip"
        };
        var path = await storage.SaveAsync(content, ct);
        var attachment = new ServiceAttachment
        {
            Id = Guid.NewGuid(), ServiceId = id, FileName = fileName, ContentType = contentType,
            SizeBytes = content.Length, StoragePath = path,
            UploadedByUserId = user.Id, UploadedAt = DateTimeOffset.UtcNow
        };
        service.Attachments.Add(attachment);
        repository.AddAttachment(attachment);
        service.UpdatedAt = DateTimeOffset.UtcNow;
        try { await repository.SaveAsync(ct); }
        catch { await storage.DeleteAsync(path, ct); throw; }
        return attachment;
    }

    public async Task<(ServiceAttachment Attachment, byte[] Content)> DownloadAsync(User user, Guid id, Guid attachmentId, CancellationToken ct)
    {
        var service = await GetAsync(user, id, ct);
        var attachment = service.Attachments.FirstOrDefault(x => x.Id == attachmentId)
            ?? throw new PortalException(404, "attachment_not_found");
        return (attachment, await storage.ReadAsync(attachment.StoragePath, ct));
    }

    public async Task DeleteAttachmentAsync(User user, Guid id, Guid attachmentId, CancellationToken ct)
    {
        var service = await GetAsync(user, id, ct);
        ServiceRules.EnsureOperatorCanEdit(service, user.Role);
        var attachment = service.Attachments.FirstOrDefault(x => x.Id == attachmentId)
            ?? throw new PortalException(404, "attachment_not_found");
        service.Attachments.Remove(attachment);
        repository.RemoveAttachment(attachment);
        service.UpdatedAt = DateTimeOffset.UtcNow;
        await repository.SaveAsync(ct);
        await storage.DeleteAsync(attachment.StoragePath, ct);
    }

    private async Task<ServiceOrder> EditableStepsAsync(User user, Guid id, CancellationToken ct)
    {
        var service = await GetAsync(user, id, ct);
        ServiceRules.EnsureOperatorCanEdit(service, user.Role);
        if (!Definition(service).HasSteps) throw new PortalException(409, "steps_not_supported");
        return service;
    }

    private ServiceTypeDefinition Definition(ServiceOrder service) =>
        catalog.ServiceTypes.First(x => x.Type == service.Type.ToString());

    private ServiceComment AddComment(ServiceOrder service, User user, string text, Guid? stepId)
    {
        var step = service.Steps.FirstOrDefault(x => x.Id == stepId);
        var title = step is null ? null : catalog.RoadMapSteps.First(x => x.Code == step.StepCode).Title["ru"];
        var comment = new ServiceComment
        {
            Id = Guid.NewGuid(), ServiceId = service.Id, StepId = stepId,
            StepTitleSnapshot = title, AuthorUserId = user.Id, Text = text,
            CreatedAt = DateTimeOffset.UtcNow
        };
        service.Comments.Add(comment);
        repository.AddComment(comment);
        return comment;
    }

    private static void EnsureParticipant(User user)
    {
        if (user.Role is not (UserRole.Customer or UserRole.Operator))
            throw new PortalException(403, "forbidden");
    }
}
