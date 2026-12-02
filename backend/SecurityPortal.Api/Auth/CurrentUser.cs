using System.Security.Claims;
using SecurityPortal.Application;
using SecurityPortal.Domain;

namespace SecurityPortal.Api.Auth;

internal static class CurrentUser
{
    public static Task<User> GetAsync(HttpContext http, PortalService service, CancellationToken ct) =>
        service.GetUserAsync(http.User.FindFirstValue("sub") ?? "",
            http.User.FindFirstValue("role") ?? "", ct);
}
