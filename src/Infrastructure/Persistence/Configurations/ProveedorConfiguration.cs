using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ProveedorConfiguration : IEntityTypeConfiguration<Proveedor>
{
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.ToTable("Proveedores");

        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Rif)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.RazonSocial)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.Telefono)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(p => p.Correo)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.Direccion)
            .HasMaxLength(300)
            .IsRequired();

        builder.HasIndex(p => p.Rif)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasIndex(p => p.Telefono)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasIndex(p => p.Correo)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");
    }
}
