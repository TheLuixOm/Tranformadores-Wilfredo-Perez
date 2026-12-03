using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.RifCedula)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.NombreRazonSocial)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.Telefono)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(c => c.Direccion)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(c => c.Correo)
            .HasMaxLength(200);

        builder.HasIndex(c => c.RifCedula)
            .IsUnique()
            .HasFilter("\"Activo\" = true");

        builder.HasIndex(c => c.NombreRazonSocial);
    }
}
