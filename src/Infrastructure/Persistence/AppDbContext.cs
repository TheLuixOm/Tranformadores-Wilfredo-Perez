using Core.Domain.Entities;
using Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();

    public DbSet<Cliente> Clientes => Set<Cliente>();

    public DbSet<ConsumoMaterial> ConsumosMaterial => Set<ConsumoMaterial>();

    public DbSet<DetalleOrdenCompra> DetallesOrdenCompra => Set<DetalleOrdenCompra>();

    public DbSet<HistorialEstado> HistorialEstados => Set<HistorialEstado>();

    public DbSet<Material> Materiales => Set<Material>();

    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();

    public DbSet<Notificacion> Notificaciones => Set<Notificacion>();

    public DbSet<OrdenCompra> OrdenesCompra => Set<OrdenCompra>();

    public DbSet<OrdenReparacion> OrdenesReparacion => Set<OrdenReparacion>();

    public DbSet<Proveedor> Proveedores => Set<Proveedor>();

    public DbSet<RegistroAuditoria> RegistrosAuditoria => Set<RegistroAuditoria>();

    public DbSet<Transformador> Transformadores => Set<Transformador>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasSequence<long>("movimiento_documento_seq");
        modelBuilder.HasSequence<long>("orden_reparacion_seq");
        modelBuilder.HasSequence<long>("orden_compra_seq");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        CatalogSeed.Apply(modelBuilder);
    }
}
