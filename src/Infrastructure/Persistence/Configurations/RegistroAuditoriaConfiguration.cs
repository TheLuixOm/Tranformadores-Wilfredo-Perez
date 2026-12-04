using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class RegistroAuditoriaConfiguration : IEntityTypeConfiguration<RegistroAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAuditoria> builder)
    {
        builder.ToTable("RegistrosAuditoria");

        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Tabla)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(r => r.Accion)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(r => r.ValoresAnteriores).HasColumnType("jsonb");
        builder.Property(r => r.ValoresNuevos).HasColumnType("jsonb");

        builder.Property(r => r.Observacion).HasMaxLength(500);

        builder.HasOne(r => r.Usuario)
            .WithMany()
            .HasForeignKey(r => r.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => new { r.Tabla, r.RegistroId });
        builder.HasIndex(r => r.Fecha);
        builder.HasIndex(r => r.UsuarioId);
    }
}
