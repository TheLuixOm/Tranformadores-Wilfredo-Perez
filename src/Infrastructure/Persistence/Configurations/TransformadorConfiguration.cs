using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class TransformadorConfiguration : IEntityTypeConfiguration<Transformador>
{
    public void Configure(EntityTypeBuilder<Transformador> builder)
    {
        builder.ToTable("Transformadores");

        builder.HasQueryFilter(e => !e.IsDeleted);

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.NumeroSerie)
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(t => t.Marca)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(t => t.PotenciaKva).HasPrecision(10, 2);

        builder.Property(t => t.TensionPrimaria)
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(t => t.TensionSecundaria)
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(t => t.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(t => t.NumeroSerie)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasIndex(t => t.Estado);
    }
}
