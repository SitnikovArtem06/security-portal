using SecurityPortal.Application;
using SecurityPortal.Domain;

namespace SecurityPortal.Api.Dtos;

public record OrderServiceRequest(string Type);
public record TransitionRequest(string? Comment);
public record AddCommentRequest(Guid? StepId, string Text);
public record SetBudgetRequest(decimal? BudgetLimit);
public record AddStepRequest(string StepCode);
public record UpdateStepRequest(decimal EstimatedCost, Guid? DependsOnStepId);
public record ReorderStepsRequest(Guid[] StepIds);
public record UploadAttachmentRequest(string FileName, string Base64Content);
public record PendingCountResponse(Guid ObjectId, int Count);
public record DownloadAttachmentResponse(string FileName, string ContentType, string Base64Content);

public record ServiceSummaryResponse(Guid Id, Guid ProtectedObjectId, string Type, string Status,
    decimal? BudgetLimit, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt)
{
    public static ServiceSummaryResponse From(ServiceOrder value) =>
        new(value.Id, value.ProtectedObjectId, value.Type.ToString(), value.Status.ToString(),
            value.BudgetLimit, value.CreatedAt, value.UpdatedAt);
}

public record ServiceStepResponse(Guid Id, string StepCode, Dictionary<string, string> Title,
    Dictionary<string, string> Description, string MeasureType, decimal EstimatedCost, int Order, Guid? DependsOnStepId);

public record ServiceAttachmentResponse(Guid Id, string FileName, string ContentType, long SizeBytes, DateTimeOffset UploadedAt)
{
    public static ServiceAttachmentResponse From(ServiceAttachment value) =>
        new(value.Id, value.FileName, value.ContentType, value.SizeBytes, value.UploadedAt);
}

public record ServiceCommentResponse(Guid Id, Guid? StepId, string? StepTitleSnapshot,
    Guid AuthorUserId, string Text, DateTimeOffset CreatedAt)
{
    public static ServiceCommentResponse From(ServiceComment value) =>
        new(value.Id, value.StepId, value.StepTitleSnapshot, value.AuthorUserId, value.Text, value.CreatedAt);
}

public record ServiceDetailResponse(Guid Id, Guid ProtectedObjectId, string Type, string Status,
    decimal? BudgetLimit, decimal TotalCost, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt,
    ServiceStepResponse[] Steps, ServiceAttachmentResponse[] Attachments, ServiceCommentResponse[] Comments)
{
    public static ServiceDetailResponse From(ServiceOrder value, SecurityCatalog catalog) =>
        new(value.Id, value.ProtectedObjectId, value.Type.ToString(), value.Status.ToString(),
            value.BudgetLimit, value.Steps.Sum(x => x.EstimatedCost), value.CreatedAt, value.UpdatedAt,
            value.Steps.OrderBy(x => x.Order).Select(step =>
            {
                var definition = catalog.RoadMapSteps.First(x => x.Code == step.StepCode);
                return new ServiceStepResponse(step.Id, step.StepCode, definition.Title, definition.Description,
                    definition.MeasureType, step.EstimatedCost, step.Order, step.DependsOnStepId);
            }).ToArray(),
            value.Attachments.OrderBy(x => x.UploadedAt).Select(ServiceAttachmentResponse.From).ToArray(),
            value.Comments.OrderBy(x => x.CreatedAt).Select(ServiceCommentResponse.From).ToArray());
}
