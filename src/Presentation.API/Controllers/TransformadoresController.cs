using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/transformadores")]
[Tags("Transformadores")]
[Authorize(Roles = "Administrador,Tecnico")]
public sealed class TransformadoresController : ControllerBase
{
    private readonly ITransformadorService _transformadores;

    public TransformadoresController(ITransformadorService transformadores)
    {
        _transformadores = transformadores;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TransformadorDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransformadorDto>>> ListAsync(CancellationToken ct)
        => Ok(await _transformadores.ListAsync(ct));

    [HttpGet("{id:guid}", Name = "GetTransformadorById")]
    [ProducesResponseType<TransformadorDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransformadorDto>> GetByIdAsync(Guid id, CancellationToken ct)
        => Ok(await _transformadores.GetByIdAsync(id, ct));

    [HttpGet("{id:guid}/historial")]
    [ProducesResponseType<IReadOnlyList<HistorialEstadoDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<HistorialEstadoDto>>> ListHistorialAsync(
        Guid id,
        CancellationToken ct)
        => Ok(await _transformadores.ListHistorialAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<TransformadorDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransformadorDto>> CreateAsync(
        CreateTransformadorRequest request,
        CancellationToken ct)
    {
        var transformador = await _transformadores.CreateAsync(request, ct);

        return CreatedAtRoute("GetTransformadorById", new { id = transformador.Id }, transformador);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<TransformadorDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransformadorDto>> UpdateAsync(
        Guid id,
        UpdateTransformadorRequest request,
        CancellationToken ct)
        => Ok(await _transformadores.UpdateAsync(id, request, ct));

    [HttpPatch("{id:guid}/estado")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<TransformadorDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransformadorDto>> CambiarEstadoAsync(
        Guid id,
        CambiarEstadoTransformadorRequest request,
        CancellationToken ct)
        => Ok(await _transformadores.CambiarEstadoAsync(id, request, ct));
}
