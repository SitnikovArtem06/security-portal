using SecurityPortal.Api.Auth;
using SecurityPortal.Api.Dtos;
using SecurityPortal.Application;

namespace SecurityPortal.Api.Handlers;

public static class ProfileHandlers
{
    public static void MapProfileEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/me", async (HttpContext http, PortalService service, CancellationToken ct) =>
        {
            var user = await CurrentUser.GetAsync(http, service, ct);
            return new MeResponse(user.Id, user.OrganizationId, user.FullName, user.Email,
                user.Role.ToString(), user.PreferredLocale);
        }).WithName("GetMe").WithTags("Profile").Produces<MeResponse>();

        api.MapPatch("/me/locale", async (LocaleRequest request, HttpContext http, PortalService service, CancellationToken ct) =>
        {
            var user = await CurrentUser.GetAsync(http, service, ct);
            user = await service.ChangeLocaleAsync(user, request.Locale, ct);
            return new MeResponse(user.Id, user.OrganizationId, user.FullName, user.Email,
                user.Role.ToString(), user.PreferredLocale);
        }).WithName("ChangeLocale").WithTags("Profile").Produces<MeResponse>();
    }
}
