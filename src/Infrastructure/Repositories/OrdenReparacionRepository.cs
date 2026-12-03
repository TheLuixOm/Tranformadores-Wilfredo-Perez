using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class OrdenReparacionRepository
    : Repository<OrdenReparacion>, IOrdenReparacionRepository
{
    public OrdenReparacionRepository(AppDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Los DTO de orden exponen número de serie, cliente y técnico, por lo que las consultas
    /// base cargan esas navegaciones.
    /// </summary>
    public override async Task<OrdenReparacion?> GetByIdAsync(
        Guid id,
        CancellationToken ct = default)
        => await ConRelaciones().FirstOrDefaultAsync(o => o.Id == id, ct);

    public override async Task<IReadOnlyList<OrdenReparacion>> ListAsync(
        CancellationToken ct = default)
        => await ConRelaciones()
            .AsNoTracking()
            .OrderByDescending(o => o.FechaRecepcion)
            .ToListAsync(ct);

    public Task<bool> TieneOrdenActivaAsync(Guid transformadorId, CancellationToken ct = default)
        => Set.AnyAsync(
            o => o.TransformadorId == transformadorId
                 && o.Estado != EstadoOrden.Entregado
                 && o.Estado != EstadoOrden.Anulada,
            ct);

    public async Task<OrdenReparacion?> GetByIdConConsumosAsync(
        Guid id,
        CancellationToken ct = default)
        => await ConRelaciones()
            .Include(o => o.Consumos)
            .ThenInclude(c => c.Material)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    private IQueryable<OrdenReparacion> ConRelaciones()
        => Set.Include(o => o.Transformador)
            .Include(o => o.Cliente)
            .Include(o => o.Tecnico);
}
