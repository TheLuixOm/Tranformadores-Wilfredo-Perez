using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class OrdenCompraConfiguration : IEntityTypeConfiguration<OrdenCompra>
{
    public void Configure(EntityTypeBuilder<OrdenCompra> builder)
    {
        builder.ToTable("OrdenesCompra");

        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.NumeroOrdenCompra)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(o => o.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(o => o.TotalUsd).HasPrecision(18, 2);

        builder.HasOne(o => o.Proveedor)
            .WithMany()
            .HasForeignKey(o => o.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Administrador)
            .WithMany()
            .HasForeignKey(o => o.AdministradorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => o.NumeroOrdenCompra).IsUnique();
        builder.HasIndex(o => o.FechaEmision);
    }
}
