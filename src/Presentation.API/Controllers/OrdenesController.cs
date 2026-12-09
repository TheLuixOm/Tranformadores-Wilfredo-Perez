using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/ordenes")]
[Tags("Órdenes de reparación")]
[Authorize(Roles = "Administrador,Tecnico")]
public sealed class OrdenesController : ControllerBase
{
    private readonly IOrdenReparacionService _ordenes;

    public OrdenesController(IOrdenReparacionService ordenes)
    {
        _ordenes = ordenes;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<OrdenReparacionDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrdenReparacionDto>>> ListAsync(CancellationToken ct)
        => Ok(await _ordenes.ListAsync(ct));

    [HttpGet("{id:guid}", Name = "GetOrdenById")]
    [ProducesResponseType<OrdenReparacionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdenReparacionDto>> GetByIdAsync(Guid id, CancellationToken ct)
        => Ok(await _ordenes.GetByIdAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<OrdenReparacionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrdenReparacionDto>> CreateAsync(
        CreateOrdenReparacionRequest request,
        CancellationToken ct)
    {
        var orden = await _ordenes.CreateAsync(request, ct);

        return CreatedAtRoute("GetOrdenById", new { id = orden.Id }, orden);
    }

    [HttpPatch("{id:guid}/estado")]
    [ProducesResponseType<OrdenReparacionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdenReparacionDto>> CambiarEstadoAsync(
        Guid id,
        EstadoOrdenRequest request,
        CancellationToken ct)
        => Ok(await _ordenes.CambiarEstadoAsync(id, request, ct));

    [HttpPost("{id:guid}/anular")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<OrdenReparacionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdenReparacionDto>> AnularAsync(
        Guid id,
        AnularOrdenRequest request,
        CancellationToken ct)
        => Ok(await _ordenes.AnularAsync(id, request, ct));

    [HttpPost("{id:guid}/entregar")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<OrdenReparacionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdenReparacionDto>> EntregarAsync(
        Guid id,
        EntregarOrdenRequest request,
        CancellationToken ct)
        => Ok(await _ordenes.EntregarAsync(id, request, ct));

    [HttpPost("{id:guid}/consumos")]
    [ProducesResponseType<ConsumoMaterialDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ConsumoMaterialDto>> ConsumirAsync(
        Guid id,
        ConsumirMaterialRequest request,
        CancellationToken ct)
    {
        var consumo = await _ordenes.ConsumirAsync(id, request, ct);

        return StatusCode(StatusCodes.Status201Created, consumo);
    }
}
