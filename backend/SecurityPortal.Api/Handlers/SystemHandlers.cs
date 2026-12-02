namespace SecurityPortal.Api.Handlers;

public static class SystemHandlers
{
    public static void MapSystemEndpoints(this WebApplication app)
    {
        app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }))
            .WithName("GetHealth").WithTags("System");
    }
}
