using Core.Domain.Entities;
using Core.Domain.Enums;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Seed;

/// <summary>
/// Datos de demostración solo para Development. Se ejecuta una vez y es idempotente.
/// Usa el repositorio de inventario real para que el stock nazca de movimientos y el Kardex cuadre.
/// </summary>
public static class DemoSeeder
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken ct = default)
    {
        if (!await context.MovimientosInventario.AnyAsync(ct))
        {
            await SeedStockInicialAsync(context, ct);
        }

        if (!await context.OrdenesReparacion.AnyAsync(ct))
        {
            await SeedOrdenEnReparacionAsync(context, ct);
        }
    }

    private static async Task SeedStockInicialAsync(AppDbContext context, CancellationToken ct)
    {
        var admin = await context.Usuarios
            .SingleAsync(u => u.Correo == "admin@twp.local", ct);

        var materiales = await context.Materiales.ToDictionaryAsync(m => m.Sku, ct);

        var inventario = new InventarioRepository(context);

        await inventario.RegistrarMovimientoAtomicoAsync(
            materiales["SKU-ELEC-001"].Id,
            TipoMovimiento.Entrada,
            MotivoMovimiento.Compra,
            120m,
            materiales["SKU-ELEC-001"].CostoUnitarioUsd,
            admin.Id,
            null,
            null,
            "Carga inicial de demostración",
            ct);

        await inventario.RegistrarMovimientoAtomicoAsync(
            materiales["SKU-ELEC-002"].Id,
            TipoMovimiento.Entrada,
            MotivoMovimiento.Compra,
            12m,
            materiales["SKU-ELEC-002"].CostoUnitarioUsd,
            admin.Id,
            null,
            null,
            "Carga inicial de demostración",
            ct);

        await inventario.RegistrarMovimientoAtomicoAsync(
            materiales["SKU-MEC-001"].Id,
            TipoMovimiento.Entrada,
            MotivoMovimiento.Compra,
            40m,
            materiales["SKU-MEC-001"].CostoUnitarioUsd,
            admin.Id,
            null,
            null,
            "Carga inicial de demostración",
            ct);

        await new UnitOfWork(context).SaveChangesAsync(ct);
    }

    private static async Task SeedOrdenEnReparacionAsync(AppDbContext context, CancellationToken ct)
    {
        var tecnico = await context.Usuarios
            .SingleAsync(u => u.Correo == "tecnico@twp.local", ct);

        var transformador = await context.Transformadores
            .SingleAsync(t => t.NumeroSerie == "TWP-2026-0001", ct);

        var cliente = await context.Clientes
            .SingleAsync(c => c.RifCedula == "J-12345678-9", ct);

        var siguiente = await context.Database
            .SqlQueryRaw<long>("SELECT nextval('orden_reparacion_seq') AS \"Value\"")
            .SingleAsync(ct);

        var orden = new OrdenReparacion
        {
            NumeroOrden = $"OR-{DateTime.UtcNow.Year}-{siguiente:D6}",
            TransformadorId = transformador.Id,
            ClienteId = cliente.Id,
            TecnicoId = tecnico.Id,
            FechaRecepcion = DateTime.UtcNow.AddDays(-3),
            MotivoIngreso = "Mantenimiento preventivo (datos de demostración)",
            CostoEstimadoUsd = 250m
        };

        orden.Transicionar(EstadoOrden.EnDiagnostico);
        orden.Transicionar(EstadoOrden.Diagnosticado);
        orden.Transicionar(EstadoOrden.PendienteAprobacion);
        orden.Transicionar(EstadoOrden.EnReparacion);
        orden.Diagnostico = "Aislamiento deteriorado y bornes flojos.";

        await context.OrdenesReparacion.AddAsync(orden, ct);
        await context.SaveChangesAsync(ct);
    }
}
