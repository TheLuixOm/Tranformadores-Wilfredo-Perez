using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/proveedores")]
[Tags("Proveedores")]
[Authorize(Roles = "Administrador,Tecnico")]
public sealed class ProveedoresController : ControllerBase
{
    private readonly IProveedorService _proveedores;

    public ProveedoresController(IProveedorService proveedores)
    {
        _proveedores = proveedores;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ProveedorDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProveedorDto>>> ListAsync(CancellationToken ct)
        => Ok(await _proveedores.ListAsync(ct));

    [HttpGet("{id:guid}", Name = "GetProveedorById")]
    [ProducesResponseType<ProveedorDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProveedorDto>> GetByIdAsync(Guid id, CancellationToken ct)
        => Ok(await _proveedores.GetByIdAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<ProveedorDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProveedorDto>> CreateAsync(
        CreateProveedorRequest request,
        CancellationToken ct)
    {
        var proveedor = await _proveedores.CreateAsync(request, ct);

        return CreatedAtRoute("GetProveedorById", new { id = proveedor.Id }, proveedor);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<ProveedorDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProveedorDto>> UpdateAsync(
        Guid id,
        UpdateProveedorRequest request,
        CancellationToken ct)
        => Ok(await _proveedores.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateAsync(Guid id, CancellationToken ct)
    {
        await _proveedores.DeactivateAsync(id, ct);

        return NoContent();
    }
}
