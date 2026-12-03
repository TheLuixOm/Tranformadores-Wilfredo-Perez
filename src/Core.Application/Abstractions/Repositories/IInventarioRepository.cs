using Core.Domain.Entities;
using Core.Domain.Enums;

namespace Core.Application.Abstractions.Repositories;

public interface IInventarioRepository
{
    /// <summary>
    /// Registra el movimiento y actualiza el stock en una sola transacción.
    /// Devuelve el movimiento con su <c>NumeroDocumento</c> y <c>SaldoResultante</c>.
    /// </summary>
    Task<MovimientoInventario> RegistrarMovimientoAtomicoAsync(
        Guid materialId,
        TipoMovimiento tipo,
        MotivoMovimiento motivo,
        decimal cantidad,
        decimal costoUnitarioUsd,
        Guid usuarioId,
        Guid? ordenCompraId,
        Guid? ordenReparacionId,
        string? referencia,
        CancellationToken ct = default);

    Task<IReadOnlyList<MovimientoInventario>> GetKardexAsync(
        Guid materialId,
        CancellationToken ct = default);
}
