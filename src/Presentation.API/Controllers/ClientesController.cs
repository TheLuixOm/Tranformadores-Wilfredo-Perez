using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/clientes")]
[Tags("Clientes")]
[Authorize(Roles = "Administrador,Tecnico")]
public sealed class ClientesController : ControllerBase
{
    private readonly IClienteService _clientes;

    public ClientesController(IClienteService clientes)
    {
        _clientes = clientes;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ClienteDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClienteDto>>> ListAsync(CancellationToken ct)
        => Ok(await _clientes.ListAsync(ct));

    [HttpGet("{id:guid}", Name = "GetClienteById")]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> GetByIdAsync(Guid id, CancellationToken ct)
        => Ok(await _clientes.GetByIdAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteDto>> CreateAsync(
        CreateClienteRequest request,
        CancellationToken ct)
    {
        var cliente = await _clientes.CreateAsync(request, ct);

        return CreatedAtRoute("GetClienteById", new { id = cliente.Id }, cliente);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> UpdateAsync(
        Guid id,
        UpdateClienteRequest request,
        CancellationToken ct)
        => Ok(await _clientes.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateAsync(Guid id, CancellationToken ct)
    {
        await _clientes.DeactivateAsync(id, ct);

        return NoContent();
    }
}
