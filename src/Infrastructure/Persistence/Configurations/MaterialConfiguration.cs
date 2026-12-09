using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("Materiales");

        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Sku)
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(m => m.Nombre)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.UnidadMedida)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.CostoUnitarioUsd).HasPrecision(18, 2);
        builder.Property(m => m.StockActual).HasPrecision(18, 3);
        builder.Property(m => m.StockMinimo).HasPrecision(18, 3);
        builder.Property(m => m.NivelPrecaucion).HasPrecision(18, 3);
        builder.Property(m => m.StockMaximo).HasPrecision(18, 3);

        // Token de concurrencia sobre la columna de sistema xmin: no crea columna física.
        builder.Property<uint>("xmin")
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .IsRowVersion();

        builder.HasOne(m => m.Categoria)
            .WithMany()
            .HasForeignKey(m => m.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.Sku)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasIndex(m => m.IsDeleted);
    }
}
