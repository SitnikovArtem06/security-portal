using SecurityPortal.Api.Auth;
using SecurityPortal.Api.Dtos;
using SecurityPortal.Application;
using SecurityPortal.Application.Ports;

namespace SecurityPortal.Api.Handlers;

public static class ObjectHandlers
{
    public static void MapObjectEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/objects", async (HttpContext http, PortalService service,
            IAssessmentRepository assessments, CancellationToken ct) =>
        {
            var user = await CurrentUser.GetAsync(http, service, ct);
            var objects = await service.ListObjectsAsync(user, ct);
            var scores = await assessments.GetCurrentScoresAsync(objects.Select(x => x.Id).ToArray(), ct);
            return objects.Select(x => ProtectedObjectResponse.From(x,
                scores.TryGetValue(x.Id, out var score) ? score : null)).ToArray();
        }).WithName("ListObjects").WithTags("Objects").Produces<ProtectedObjectResponse[]>();

        api.MapPost("/objects", async (CreateObjectRequest request, HttpContext http, PortalService service, CancellationToken ct) =>
        {
            var user = await CurrentUser.GetAsync(http, service, ct);
            var value = await service.CreateObjectAsync(user, request.Name, request.Kind, request.Description, ct);
            return Results.Created($"/api/objects/{value.Id}", ProtectedObjectResponse.From(value));
        }).WithName("CreateObject").WithTags("Objects").Produces<ProtectedObjectResponse>(201);

        api.MapGet("/objects/{id:guid}", async (Guid id, HttpContext http, PortalService service,
            IAssessmentRepository assessments, CancellationToken ct) =>
        {
            var user = await CurrentUser.GetAsync(http, service, ct);
            var value = await service.GetObjectAsync(user, id, ct);
            var scores = await assessments.GetCurrentScoresAsync([id], ct);
            return ProtectedObjectResponse.From(value, scores.TryGetValue(id, out var score) ? score : null);
        }).WithName("GetObject").WithTags("Objects").Produces<ProtectedObjectResponse>();
    }
}
