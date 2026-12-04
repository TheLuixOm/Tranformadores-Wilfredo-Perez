using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class OrdenReparacionConfiguration : IEntityTypeConfiguration<OrdenReparacion>
{
    public void Configure(EntityTypeBuilder<OrdenReparacion> builder)
    {
        builder.ToTable("OrdenesReparacion");

        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.NumeroOrden)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(o => o.MotivoIngreso)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(o => o.Diagnostico).HasMaxLength(2000);
        builder.Property(o => o.PersonaRetira).HasMaxLength(150);
        builder.Property(o => o.DocumentoPersonaRetira).HasMaxLength(40);
        builder.Property(o => o.ObservacionesEntrega).HasMaxLength(1000);
        builder.Property(o => o.MotivoAnulacion).HasMaxLength(500);

        builder.Property(o => o.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(o => o.CostoEstimadoUsd).HasPrecision(18, 2);
        builder.Property(o => o.CostoRealUsd).HasPrecision(18, 2);

        builder.HasOne(o => o.Transformador)
            .WithMany()
            .HasForeignKey(o => o.TransformadorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Cliente)
            .WithMany()
            .HasForeignKey(o => o.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Tecnico)
            .WithMany()
            .HasForeignKey(o => o.TecnicoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.Consumos)
            .WithOne(c => c.OrdenReparacion)
            .HasForeignKey(c => c.OrdenReparacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => o.NumeroOrden).IsUnique();
        builder.HasIndex(o => o.FechaRecepcion);
        builder.HasIndex(o => o.Estado);

        // Regla de negocio: un transformador solo puede tener una orden activa.
        builder.HasIndex(o => o.TransformadorId)
            .IsUnique()
            .HasFilter("\"Estado\" NOT IN ('Entregado', 'Anulada') AND \"IsDeleted\" = false");
    }
}
