using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class ClienteRepository : Repository<Cliente>, IClienteRepository
{
    public ClienteRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<bool> ExistsRifCedulaAsync(
        string rifCedula,
        Guid? excludeId = null,
        CancellationToken ct = default)
        => Set.AnyAsync(
            c => !c.IsDeleted
                 && c.RifCedula == rifCedula
                 && (excludeId == null || c.Id != excludeId),
            ct);

    public Task<bool> TieneOrdenesReparacionAsync(Guid clienteId, CancellationToken ct = default)
        => Context.OrdenesReparacion.AnyAsync(o => o.ClienteId == clienteId, ct);
}
