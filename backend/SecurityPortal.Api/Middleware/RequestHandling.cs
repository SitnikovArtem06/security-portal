using System.Diagnostics;
using SecurityPortal.Application;

namespace SecurityPortal.Api.Middleware;

public static class RequestHandling
{
    public static void UsePortalRequestHandling(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            var started = Stopwatch.GetTimestamp();
            try { await next(); }
            catch (PortalException ex) { await ApiProblem.WriteAsync(context, ex.Status, ex.Code); }
            catch (Exception ex)
            {
                app.Logger.LogError(ex, "Unhandled request error at {Path}", context.Request.Path);
                if (!context.Response.HasStarted)
                    await ApiProblem.WriteAsync(context, 500, "internal_error");
            }
            finally
            {
                app.Logger.LogInformation("HTTP {Method} {Path} returned {StatusCode} in {ElapsedMs} ms",
                    context.Request.Method, context.Request.Path, context.Response.StatusCode,
                    Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            }
        });
    }
}
