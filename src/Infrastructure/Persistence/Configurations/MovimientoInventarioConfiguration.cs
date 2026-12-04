using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class MovimientoInventarioConfiguration : IEntityTypeConfiguration<MovimientoInventario>
{
    public void Configure(EntityTypeBuilder<MovimientoInventario> builder)
    {
        builder.ToTable("MovimientosInventario");

        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.NumeroDocumento)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(m => m.Tipo)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.Motivo)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.Cantidad).HasPrecision(18, 3);
        builder.Property(m => m.CostoUnitarioUsd).HasPrecision(18, 2);
        builder.Property(m => m.SaldoResultante).HasPrecision(18, 3);

        builder.Property(m => m.Referencia).HasMaxLength(200);

        builder.HasOne(m => m.Material)
            .WithMany()
            .HasForeignKey(m => m.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Usuario)
            .WithMany()
            .HasForeignKey(m => m.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.OrdenCompra)
            .WithMany()
            .HasForeignKey(m => m.OrdenCompraId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.OrdenReparacion)
            .WithMany()
            .HasForeignKey(m => m.OrdenReparacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.NumeroDocumento).IsUnique();
        builder.HasIndex(m => m.Fecha);
        builder.HasIndex(m => m.MaterialId);
        builder.HasIndex(m => m.UsuarioId);
    }
}
