using Core.Application.Dtos;

namespace Core.Application.Services;

public interface IInventarioService
{
    Task<IReadOnlyList<MovimientoInventarioDto>> GetKardexAsync(Guid materialId, CancellationToken ct = default);

    Task<MovimientoInventarioDto> RegistrarEntradaAsync(RegistrarEntradaRequest request, CancellationToken ct = default);

    Task<MovimientoInventarioDto> RegistrarSalidaAsync(RegistrarMovimientoRequest request, CancellationToken ct = default);

    Task<MovimientoInventarioDto> RegistrarAjusteAsync(RegistrarAjusteRequest request, CancellationToken ct = default);
}

public sealed class InventarioService : IInventarioService
{
    public Task<IReadOnlyList<MovimientoInventarioDto>> GetKardexAsync(Guid materialId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<MovimientoInventarioDto> RegistrarEntradaAsync(RegistrarEntradaRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<MovimientoInventarioDto> RegistrarSalidaAsync(RegistrarMovimientoRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<MovimientoInventarioDto> RegistrarAjusteAsync(RegistrarAjusteRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();
}
