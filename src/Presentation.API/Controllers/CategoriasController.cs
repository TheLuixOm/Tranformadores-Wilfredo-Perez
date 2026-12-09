using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/categorias")]
[Tags("Categorías")]
[Authorize(Roles = "Administrador,Tecnico")]
public sealed class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categorias;

    public CategoriasController(ICategoriaService categorias)
    {
        _categorias = categorias;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CategoriaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoriaDto>>> ListAsync(CancellationToken ct)
        => Ok(await _categorias.ListAsync(ct));

    [HttpGet("{id:guid}", Name = "GetCategoriaById")]
    [ProducesResponseType<CategoriaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> GetByIdAsync(Guid id, CancellationToken ct)
        => Ok(await _categorias.GetByIdAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<CategoriaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaDto>> CreateAsync(
        CreateCategoriaRequest request,
        CancellationToken ct)
    {
        var categoria = await _categorias.CreateAsync(request, ct);

        return CreatedAtRoute("GetCategoriaById", new { id = categoria.Id }, categoria);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<CategoriaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaDto>> UpdateAsync(
        Guid id,
        UpdateCategoriaRequest request,
        CancellationToken ct)
        => Ok(await _categorias.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateAsync(Guid id, CancellationToken ct)
    {
        await _categorias.DeactivateAsync(id, ct);

        return NoContent();
    }
}
