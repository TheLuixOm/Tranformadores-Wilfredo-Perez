using Core.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

/// <summary>
/// Controlador de demostración del <see cref="Middleware.ExceptionMiddleware"/>.
/// Se elimina del pipeline fuera de Development (ver <c>AddPresentation</c>).
/// </summary>
[ApiController]
[Route("api/diagnostics")]
[Tags("Diagnóstico")]
[AllowAnonymous]
public sealed class DiagnosticsController : ControllerBase
{
    [HttpGet("error")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public IActionResult Error()
        => throw new Exception("Excepción simulada para probar el ExceptionMiddleware.");

    [HttpGet("not-found")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public IActionResult NotFoundDemo()
        => throw new NotFoundException("Recurso simulado no encontrado.");

    [HttpGet("validation")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public IActionResult ValidationDemo()
        => throw new ValidationException(new Dictionary<string, string[]>
        {
            ["Nombre"] = ["El nombre es obligatorio.", "Debe tener al menos 3 caracteres."]
        });

    [HttpGet("conflict")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public IActionResult ConflictDemo()
        => throw new ConflictException("Conflicto simulado.");

    [HttpGet("business-rule")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public IActionResult BusinessRuleDemo()
        => throw new BusinessRuleException("Regla de negocio simulada.");

    [HttpGet("forbidden")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public IActionResult ForbiddenDemo()
        => throw new ForbiddenException("Acceso simulado denegado.");
}
