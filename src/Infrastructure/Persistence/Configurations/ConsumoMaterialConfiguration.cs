using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ConsumoMaterialConfiguration : IEntityTypeConfiguration<ConsumoMaterial>
{
    public void Configure(EntityTypeBuilder<ConsumoMaterial> builder)
    {
        builder.ToTable("ConsumosMaterial");

        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Cantidad).HasPrecision(18, 3);
        builder.Property(c => c.CostoUnitarioUsd).HasPrecision(18, 2);
        builder.Property(c => c.SubtotalUsd).HasPrecision(18, 2);

        builder.HasOne(c => c.Material)
            .WithMany()
            .HasForeignKey(c => c.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => c.OrdenReparacionId);
        builder.HasIndex(c => c.MaterialId);
    }
}
