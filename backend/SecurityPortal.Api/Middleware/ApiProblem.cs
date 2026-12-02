using System.Globalization;
using System.Resources;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace SecurityPortal.Api.Middleware;

internal static class ApiProblem
{
    private static readonly ResourceManager Messages = new("SecurityPortal.Api.Resources.Errors", typeof(Program).Assembly);

    public static async Task WriteAsync(HttpContext http, int status, string code)
    {
        if (http.Response.HasStarted) return;
        var locale = http.Request.Headers.AcceptLanguage.ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "ru";
        var message = Messages.GetString(code, CultureInfo.GetCultureInfo(locale)) ?? code;
        http.Response.StatusCode = status;
        http.Response.ContentType = "application/problem+json";
        var problem = new ProblemDetails { Status = status, Title = message, Detail = message, Type = $"https://httpstatuses.io/{status}" };
        problem.Extensions["code"] = code;
        await http.Response.WriteAsync(JsonSerializer.Serialize(problem, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }
}
