using System.Diagnostics;
using Core.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Middleware;

/// <summary>
/// Captura todas las excepciones no controladas y responde RFC 7807
/// (<c>application/problem+json</c>). Los controladores no llevan try-catch.
/// </summary>
public sealed class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente cerró la conexión: no hay respuesta que escribir.
        }
        catch (Exception exception)
        {
            await EscribirProblemDetailsAsync(context, exception);
        }
    }

    private async Task EscribirProblemDetailsAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogError(exception, "La respuesta ya había iniciado; no se puede escribir el ProblemDetails.");
            return;
        }

        var (status, title, detail) = Mapear(exception);

        if (status >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Error no controlado en {Metodo} {Ruta}.", context.Request.Method, context.Request.Path);
        }
        else
        {
            _logger.LogWarning(exception, "Error controlado ({Status}) en {Metodo} {Ruta}.", status, context.Request.Method, context.Request.Path);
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

        if (exception is ValidationException validation)
        {
            problem.Extensions["errors"] = validation.Errors;
        }

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: context.RequestAborted);
    }

    private (int Status, string Title, string Detail) Mapear(Exception exception) => exception switch
    {
        NotFoundException e => (StatusCodes.Status404NotFound, "Recurso no encontrado", e.Message),
        ValidationException e => (StatusCodes.Status400BadRequest, "Solicitud inválida", e.Message),
        BusinessRuleException e => (StatusCodes.Status400BadRequest, "Regla de negocio violada", e.Message),
        ConflictException e => (StatusCodes.Status409Conflict, "Conflicto", e.Message),
        UnauthorizedException e => (StatusCodes.Status401Unauthorized, "No autenticado", e.Message),
        ForbiddenException e => (StatusCodes.Status403Forbidden, "Acceso denegado", e.Message),
        BadHttpRequestException e => (e.StatusCode, "Solicitud inválida", e.Message),
        _ => (
            StatusCodes.Status500InternalServerError,
            "Error interno del servidor",
            _environment.IsDevelopment()
                ? exception.ToString()
                : "Ocurrió un error inesperado. Consulte los logs del servidor.")
    };
}
