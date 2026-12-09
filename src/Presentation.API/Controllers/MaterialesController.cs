using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/materiales")]
[Tags("Materiales")]
[Authorize(Roles = "Administrador,Tecnico")]
public sealed class MaterialesController : ControllerBase
{
    private readonly IMaterialService _materiales;
    private readonly IInventarioService _inventario;

    public MaterialesController(IMaterialService materiales, IInventarioService inventario)
    {
        _materiales = materiales;
        _inventario = inventario;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<MaterialDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MaterialDto>>> ListAsync(CancellationToken ct)
        => Ok(await _materiales.ListAsync(ct));

    [HttpGet("{id:guid}", Name = "GetMaterialById")]
    [ProducesResponseType<MaterialDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MaterialDto>> GetByIdAsync(Guid id, CancellationToken ct)
        => Ok(await _materiales.GetByIdAsync(id, ct));

    [HttpGet("{id:guid}/kardex")]
    [ProducesResponseType<IReadOnlyList<MovimientoInventarioDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<MovimientoInventarioDto>>> GetKardexAsync(
        Guid id,
        CancellationToken ct)
        => Ok(await _inventario.GetKardexAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<MaterialDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MaterialDto>> CreateAsync(
        CreateMaterialRequest request,
        CancellationToken ct)
    {
        var material = await _materiales.CreateAsync(request, ct);

        return CreatedAtRoute("GetMaterialById", new { id = material.Id }, material);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<MaterialDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MaterialDto>> UpdateAsync(
        Guid id,
        UpdateMaterialRequest request,
        CancellationToken ct)
        => Ok(await _materiales.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateAsync(Guid id, CancellationToken ct)
    {
        await _materiales.DeactivateAsync(id, ct);

        return NoContent();
    }
}
