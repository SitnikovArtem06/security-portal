using SecurityPortal.Application;
using SecurityPortal.Api.Auth;
using SecurityPortal.Api.Dtos;

namespace SecurityPortal.Api.Handlers;

public static class ServiceHandlers
{
    public static void MapServiceEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/catalog/service-types", async (HttpContext http, PortalService portal,
            ServiceOrderService services, CancellationToken ct) =>
            services.GetTypes(await CurrentUser.GetAsync(http, portal, ct)))
            .WithName("GetServiceTypes").WithTags("Catalogs").Produces<ServiceTypeDefinition[]>();
        api.MapGet("/catalog/roadmap-steps", async (HttpContext http, PortalService portal,
            ServiceOrderService services, CancellationToken ct) =>
            services.GetStepCatalog(await CurrentUser.GetAsync(http, portal, ct)))
            .WithName("GetRoadMapStepCatalog").WithTags("Catalogs").Produces<RoadMapStepDefinition[]>();
        api.MapGet("/services/pending", async (HttpContext http, PortalService portal,
            ServiceOrderService services, CancellationToken ct) =>
        {
            var counts = await services.PendingCountsAsync(await CurrentUser.GetAsync(http, portal, ct), ct);
            return counts.Select(x => new PendingCountResponse(x.Key, x.Value)).ToArray();
        }).WithName("GetPendingServiceCounts").WithTags("Services").Produces<PendingCountResponse[]>();
        api.MapGet("/objects/{objectId:guid}/services", async (Guid objectId, HttpContext http,
            PortalService portal, ServiceOrderService services, CancellationToken ct) =>
            (await services.ListAsync(await CurrentUser.GetAsync(http, portal, ct), objectId, ct))
                .Select(ServiceSummaryResponse.From).ToArray())
            .WithName("ListObjectServices").WithTags("Services").Produces<ServiceSummaryResponse[]>();
        api.MapPost("/objects/{objectId:guid}/services", async (Guid objectId, OrderServiceRequest request,
            HttpContext http, PortalService portal, ServiceOrderService services, CancellationToken ct) =>
        {
            var value = await services.OrderAsync(await CurrentUser.GetAsync(http, portal, ct), objectId, request.Type, ct);
            return Results.Created($"/api/services/{value.Id}", ServiceSummaryResponse.From(value));
        }).WithName("OrderService").WithTags("Services").Produces<ServiceSummaryResponse>(201);
        api.MapGet("/services/{id:guid}", async (Guid id, HttpContext http, PortalService portal,
            ServiceOrderService services, SecurityCatalog catalog, CancellationToken ct) =>
            ServiceDetailResponse.From(await services.GetAsync(await CurrentUser.GetAsync(http, portal, ct), id, ct), catalog))
            .WithName("GetService").WithTags("Services").Produces<ServiceDetailResponse>();
        MapTransition(api, "send-to-customer", "SendServiceToCustomer", ServiceAction.SendToCustomer);
        MapTransition(api, "approve", "ApproveService", ServiceAction.Approve);
        MapTransition(api, "return", "ReturnService", ServiceAction.ReturnForRevision);
        MapTransition(api, "reject", "RejectService", ServiceAction.Reject);
        api.MapPost("/services/{id:guid}/comments", async (Guid id, AddCommentRequest request,
            HttpContext http, PortalService portal, ServiceOrderService services, CancellationToken ct) =>
            ServiceCommentResponse.From(await services.CommentAsync(await CurrentUser.GetAsync(http, portal, ct),
                id, request.StepId, request.Text, ct)))
            .WithName("AddServiceComment").WithTags("Services").Produces<ServiceCommentResponse>();
        api.MapPut("/services/{id:guid}/budget", async (Guid id, SetBudgetRequest request,
            HttpContext http, PortalService portal, ServiceOrderService services, SecurityCatalog catalog, CancellationToken ct) =>
            ServiceDetailResponse.From(await services.SetBudgetAsync(await CurrentUser.GetAsync(http, portal, ct),
                id, request.BudgetLimit, ct), catalog))
            .WithName("SetServiceBudget").WithTags("Services").Produces<ServiceDetailResponse>();
        api.MapPost("/services/{id:guid}/steps", async (Guid id, AddStepRequest request,
            HttpContext http, PortalService portal, ServiceOrderService services, SecurityCatalog catalog, CancellationToken ct) =>
            ServiceDetailResponse.From(await services.AddStepAsync(await CurrentUser.GetAsync(http, portal, ct),
                id, request.StepCode, ct), catalog))
            .WithName("AddServiceStep").WithTags("Services").Produces<ServiceDetailResponse>();
        api.MapPut("/services/{id:guid}/steps/order", async (Guid id, ReorderStepsRequest request,
            HttpContext http, PortalService portal, ServiceOrderService services, SecurityCatalog catalog, CancellationToken ct) =>
            ServiceDetailResponse.From(await services.ReorderAsync(await CurrentUser.GetAsync(http, portal, ct),
                id, request.StepIds, ct), catalog))
            .WithName("ReorderServiceSteps").WithTags("Services").Produces<ServiceDetailResponse>();
        api.MapPut("/services/{id:guid}/steps/{stepId:guid}", async (Guid id, Guid stepId, UpdateStepRequest request,
            HttpContext http, PortalService portal, ServiceOrderService services, SecurityCatalog catalog, CancellationToken ct) =>
            ServiceDetailResponse.From(await services.UpdateStepAsync(await CurrentUser.GetAsync(http, portal, ct),
                id, stepId, request.EstimatedCost, request.DependsOnStepId, ct), catalog))
            .WithName("UpdateServiceStep").WithTags("Services").Produces<ServiceDetailResponse>();
        api.MapDelete("/services/{id:guid}/steps/{stepId:guid}", async (Guid id, Guid stepId,
            HttpContext http, PortalService portal, ServiceOrderService services, SecurityCatalog catalog, CancellationToken ct) =>
            ServiceDetailResponse.From(await services.DeleteStepAsync(await CurrentUser.GetAsync(http, portal, ct),
                id, stepId, ct), catalog))
            .WithName("DeleteServiceStep").WithTags("Services").Produces<ServiceDetailResponse>();
        api.MapPost("/services/{id:guid}/attachments", async (Guid id, UploadAttachmentRequest request,
            HttpContext http, PortalService portal, ServiceOrderService services, CancellationToken ct) =>
            ServiceAttachmentResponse.From(await services.UploadAsync(await CurrentUser.GetAsync(http, portal, ct),
                id, request.FileName, request.Base64Content, ct)))
            .WithName("UploadServiceAttachment").WithTags("Services").Produces<ServiceAttachmentResponse>();
        api.MapGet("/services/{id:guid}/attachments/{attachmentId:guid}/download", async (Guid id, Guid attachmentId,
            HttpContext http, PortalService portal, ServiceOrderService services, CancellationToken ct) =>
        {
            var (attachment, content) = await services.DownloadAsync(await CurrentUser.GetAsync(http, portal, ct), id, attachmentId, ct);
            return new DownloadAttachmentResponse(attachment.FileName, attachment.ContentType, Convert.ToBase64String(content));
        }).WithName("DownloadServiceAttachment").WithTags("Services").Produces<DownloadAttachmentResponse>();
        api.MapDelete("/services/{id:guid}/attachments/{attachmentId:guid}", async (Guid id, Guid attachmentId,
            HttpContext http, PortalService portal, ServiceOrderService services, CancellationToken ct) =>
        {
            await services.DeleteAttachmentAsync(await CurrentUser.GetAsync(http, portal, ct), id, attachmentId, ct);
            return Results.NoContent();
        }).WithName("DeleteServiceAttachment").WithTags("Services").Produces(204);
    }

    private static void MapTransition(RouteGroupBuilder api, string route, string name, ServiceAction action)
    {
        api.MapPost($"/services/{{id:guid}}/{route}", async (Guid id, TransitionRequest request,
            HttpContext http, PortalService portal, ServiceOrderService services, SecurityCatalog catalog, CancellationToken ct) =>
            ServiceDetailResponse.From(await services.TransitionAsync(await CurrentUser.GetAsync(http, portal, ct),
                id, action, request.Comment, ct), catalog))
            .WithName(name).WithTags("Services").Produces<ServiceDetailResponse>();
    }
}
