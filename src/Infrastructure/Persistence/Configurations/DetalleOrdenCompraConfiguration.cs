using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class DetalleOrdenCompraConfiguration : IEntityTypeConfiguration<DetalleOrdenCompra>
{
    public void Configure(EntityTypeBuilder<DetalleOrdenCompra> builder)
    {
        builder.ToTable("DetallesOrdenCompra");

        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.CantidadSolicitada).HasPrecision(18, 3);
        builder.Property(d => d.CantidadRecibida).HasPrecision(18, 3);
        builder.Property(d => d.CostoUnitarioUsd).HasPrecision(18, 2);
        builder.Property(d => d.SubtotalUsd).HasPrecision(18, 2);

        builder.HasOne(d => d.OrdenCompra)
            .WithMany(o => o.Detalles)
            .HasForeignKey(d => d.OrdenCompraId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Material)
            .WithMany()
            .HasForeignKey(d => d.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(d => new { d.OrdenCompraId, d.MaterialId }).IsUnique();
    }
}
