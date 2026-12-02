using SecurityPortal.Api.Auth;
using SecurityPortal.Api.Dtos;
using SecurityPortal.Application;
using SecurityPortal.Application.Ports;

namespace SecurityPortal.Api.Handlers;

public static class OrganizationHandlers
{
    public static void MapOrganizationEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/organizations", async (HttpContext http, PortalService service, CancellationToken ct) =>
        {
            var user = await CurrentUser.GetAsync(http, service, ct);
            return (await service.ListOrganizationsAsync(user, ct)).Select(OrganizationResponse.From).ToArray();
        }).WithName("ListOrganizations").WithTags("Organizations").Produces<OrganizationResponse[]>();

        api.MapGet("/organizations/{id:guid}", async (Guid id, HttpContext http, PortalService service, CancellationToken ct) =>
        {
            var user = await CurrentUser.GetAsync(http, service, ct);
            return OrganizationResponse.From(await service.GetOrganizationAsync(user, id, ct));
        }).WithName("GetOrganization").WithTags("Organizations").Produces<OrganizationResponse>();

        api.MapGet("/organizations/{id:guid}/objects", async (Guid id, HttpContext http, PortalService service,
            IAssessmentRepository assessments, CancellationToken ct) =>
        {
            var user = await CurrentUser.GetAsync(http, service, ct);
            var objects = await service.ListOrganizationObjectsAsync(user, id, ct);
            var scores = await assessments.GetCurrentScoresAsync(objects.Select(x => x.Id).ToArray(), ct);
            return objects.Select(x => ProtectedObjectResponse.From(x,
                scores.TryGetValue(x.Id, out var score) ? score : null)).ToArray();
        }).WithName("ListOrganizationObjects").WithTags("Organizations").Produces<ProtectedObjectResponse[]>();
    }
}
