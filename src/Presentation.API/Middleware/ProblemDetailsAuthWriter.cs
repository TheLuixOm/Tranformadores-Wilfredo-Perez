using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Middleware;

/// <summary>
/// Escribe respuestas RFC 7807 para los 401/403 que genera el pipeline de autenticación
/// (<c>JwtBearerEvents</c>), reutilizando el mismo formato que <see cref="ExceptionMiddleware"/>.
/// </summary>
public static class ProblemDetailsAuthWriter
{
    public static async Task EscribirAsync(
        HttpContext context,
        int status,
        string title,
        string detail,
        string? wwwAuthenticate = null)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path,
            Type = $"https://httpstatuses.com/{status}"
        };

        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        if (wwwAuthenticate is not null)
        {
            context.Response.Headers.WWWAuthenticate = wwwAuthenticate;
        }

        await context.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: context.RequestAborted);
    }
}
