using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/inventario")]
[Tags("Inventario")]
[Authorize(Roles = "Administrador")]
public sealed class InventarioController : ControllerBase
{
    private readonly IInventarioService _inventario;

    public InventarioController(IInventarioService inventario)
    {
        _inventario = inventario;
    }

    [HttpPost("entradas")]
    [ProducesResponseType<MovimientoInventarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovimientoInventarioDto>> RegistrarEntradaAsync(
        RegistrarEntradaRequest request,
        CancellationToken ct)
    {
        var movimiento = await _inventario.RegistrarEntradaAsync(request, ct);

        return StatusCode(StatusCodes.Status201Created, movimiento);
    }

    [HttpPost("salidas")]
    [ProducesResponseType<MovimientoInventarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MovimientoInventarioDto>> RegistrarSalidaAsync(
        RegistrarMovimientoRequest request,
        CancellationToken ct)
    {
        var movimiento = await _inventario.RegistrarSalidaAsync(request, ct);

        return StatusCode(StatusCodes.Status201Created, movimiento);
    }

    [HttpPost("ajustes")]
    [ProducesResponseType<MovimientoInventarioDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MovimientoInventarioDto>> RegistrarAjusteAsync(
        RegistrarAjusteRequest request,
        CancellationToken ct)
    {
        var movimiento = await _inventario.RegistrarAjusteAsync(request, ct);

        return StatusCode(StatusCodes.Status201Created, movimiento);
    }

    [HttpPost("consumos")]
    [ProducesResponseType<ConsumoMaterialDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ConsumoMaterialDto>> RegistrarConsumoAsync(
        RegistrarConsumoRequest request,
        CancellationToken ct)
    {
        var consumo = await _inventario.RegistrarConsumoAsync(request, ct);

        return StatusCode(StatusCodes.Status201Created, consumo);
    }
}
