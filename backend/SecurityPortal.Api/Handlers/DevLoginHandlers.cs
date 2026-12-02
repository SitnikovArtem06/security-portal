using SecurityPortal.Api.Auth;
using SecurityPortal.Api.Dtos;
using SecurityPortal.Application;
using SecurityPortal.Application.Ports;

namespace SecurityPortal.Api.Handlers;

public static class DevLoginHandlers
{
    public static void MapDevelopmentLogin(this WebApplication app)
    {
        app.MapPost("/api/dev/login", async (DevLoginRequest request, IPortalRepository repository,
            DevTokenIssuer tokens, CancellationToken ct) =>
        {
            if (request.UserKey is not ("customer" or "operator" or "admin"))
                throw new PortalException(400, "invalid_user_key");
            var user = await repository.FindUserAsync(request.UserKey, ct)
                ?? throw new PortalException(403, "user_not_registered");
            return Results.Ok(new LoginResponse(tokens.Issue(user)));
        }).WithName("DevLogin").WithTags("Development").Produces<LoginResponse>();
    }
}
