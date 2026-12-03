using Core.Application.Dtos;

namespace Core.Application.Services;

public interface IOrdenReparacionService
{
    Task<IReadOnlyList<OrdenReparacionDto>> ListAsync(CancellationToken ct = default);

    Task<OrdenReparacionDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<OrdenReparacionDto> CreateAsync(CreateOrdenReparacionRequest request, CancellationToken ct = default);

    Task<OrdenReparacionDto> CambiarEstadoAsync(Guid id, EstadoOrdenRequest request, CancellationToken ct = default);

    Task<OrdenReparacionDto> AnularAsync(Guid id, AnularOrdenRequest request, CancellationToken ct = default);

    Task<OrdenReparacionDto> EntregarAsync(Guid id, EntregarOrdenRequest request, CancellationToken ct = default);

    Task<ConsumoMaterialDto> ConsumirAsync(Guid id, ConsumirMaterialRequest request, CancellationToken ct = default);
}

public sealed class OrdenReparacionService : IOrdenReparacionService
{
    public Task<IReadOnlyList<OrdenReparacionDto>> ListAsync(CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<OrdenReparacionDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<OrdenReparacionDto> CreateAsync(CreateOrdenReparacionRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<OrdenReparacionDto> CambiarEstadoAsync(Guid id, EstadoOrdenRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<OrdenReparacionDto> AnularAsync(Guid id, AnularOrdenRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<OrdenReparacionDto> EntregarAsync(Guid id, EntregarOrdenRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<ConsumoMaterialDto> ConsumirAsync(Guid id, ConsumirMaterialRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();
}
