using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class NotificacionConfiguration : IEntityTypeConfiguration<Notificacion>
{
    public void Configure(EntityTypeBuilder<Notificacion> builder)
    {
        builder.ToTable("Notificaciones");

        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Tipo)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(n => n.Mensaje)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasOne(n => n.Usuario)
            .WithMany()
            .HasForeignKey(n => n.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(n => n.Material)
            .WithMany()
            .HasForeignKey(n => n.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(n => n.OrdenReparacion)
            .WithMany()
            .HasForeignKey(n => n.OrdenReparacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(n => n.UsuarioId);
        builder.HasIndex(n => n.Fecha);
        builder.HasIndex(n => n.Leida);
    }
}
