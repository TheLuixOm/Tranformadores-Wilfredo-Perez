using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Seed;

/// <summary>
/// Datos maestros fijos para que la API arranque con catálogos y credenciales de desarrollo.
/// No siembra stock ni datos transaccionales: el stock nace de movimientos (ver <see cref="DemoSeeder"/>).
/// Contraseñas de desarrollo (formato PBKDF2-SHA256):
/// <list type="bullet">
///   <item><c>admin@twp.local</c> / <c>Admin123!</c></item>
///   <item><c>tecnico@twp.local</c> / <c>Tecnico123!</c></item>
///   <item><c>sistema@twp.local</c> / credencial aleatoria, solo para usuario de sistema</item>
/// </list>
/// </summary>
internal static class CatalogSeed
{
    private const string HashAdmin =
        "PBKDF2-SHA256$210000$Y7Rd8vpYBRQP4LZ7VgKHpQ==$yJ26Gli4Iz13y5fuG1z4HfJBRRIrumA/i4Rz/51KP/0=";

    private const string HashTecnico =
        "PBKDF2-SHA256$210000$nmMscvG3sILE3gs+FNMRiw==$Z6icbYB3k639Kh4bnR/wO+EoFuwG3fIqDGkYgWAZ/Lo=";

    private const string HashSistema =
        "PBKDF2-SHA256$210000$ytLIs/CNtbDQjEvRd5RcwA==$W5gAh+EH5hSAm7N+exn1ZaE8fNY6PYbNw/BH72gR0yc=";

    /// <summary>Fecha UTC determinista para que <c>HasData</c> no dependa del reloj de la máquina.</summary>
    private static readonly DateTime FechaSeed = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Apply(ModelBuilder modelBuilder)
    {
        SeedUsuarios(modelBuilder);
        SeedCategorias(modelBuilder);
        SeedProveedores(modelBuilder);
        SeedMateriales(modelBuilder);
        SeedClientes(modelBuilder);
        SeedTransformadores(modelBuilder);
    }

    private static void SeedUsuarios(ModelBuilder modelBuilder)
        => modelBuilder.Entity<Usuario>().HasData(
            new
            {
                Id = Guid.Parse("a0000000-0000-0000-0000-000000000001"),
                Nombre = "Administrador TWP",
                Correo = "admin@twp.local",
                PasswordHash = HashAdmin,
                Rol = RolUsuario.Administrador,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("a0000000-0000-0000-0000-000000000002"),
                Nombre = "Técnico TWP",
                Correo = "tecnico@twp.local",
                PasswordHash = HashTecnico,
                Rol = RolUsuario.Tecnico,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("a0000000-0000-0000-0000-000000000003"),
                Nombre = "Sistema TWP",
                Correo = "sistema@twp.local",
                PasswordHash = HashSistema,
                Rol = RolUsuario.Administrador,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            });

    private static void SeedCategorias(ModelBuilder modelBuilder)
        => modelBuilder.Entity<Categoria>().HasData(
            new
            {
                Id = Guid.Parse("c0000000-0000-0000-0000-000000000001"),
                Nombre = "Otros",
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("c0000000-0000-0000-0000-000000000002"),
                Nombre = "Eléctrico",
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("c0000000-0000-0000-0000-000000000003"),
                Nombre = "Mecánico",
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("c0000000-0000-0000-0000-000000000004"),
                Nombre = "Consumibles",
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            });

    private static void SeedProveedores(ModelBuilder modelBuilder)
        => modelBuilder.Entity<Proveedor>().HasData(
            new
            {
                Id = Guid.Parse("b0000000-0000-0000-0000-000000000001"),
                Rif = "J-30123456-7",
                RazonSocial = "Suministros Eléctricos Andinos, C.A.",
                Telefono = "+58-212-5550101",
                Correo = "ventas@sea.com.ve",
                Direccion = "Av. Principal, Caracas",
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("b0000000-0000-0000-0000-000000000002"),
                Rif = "J-30987654-3",
                RazonSocial = "Repuestos Industriales del Centro, C.A.",
                Telefono = "+58-241-5550202",
                Correo = "compras@ric.com.ve",
                Direccion = "Zona Industrial, Valencia",
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            });

    private static void SeedMateriales(ModelBuilder modelBuilder)
        => modelBuilder.Entity<Material>().HasData(
            new
            {
                Id = Guid.Parse("d0000000-0000-0000-0000-000000000001"),
                Sku = "SKU-ELEC-001",
                Nombre = "Cable de cobre 12 AWG",
                CategoriaId = Guid.Parse("c0000000-0000-0000-0000-000000000002"),
                UnidadMedida = UnidadMedida.Unidad,
                CostoUnitarioUsd = 12.50m,
                StockActual = 0m,
                StockMinimo = 20m,
                NivelPrecaucion = (decimal?)10m,
                StockMaximo = (decimal?)100m,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("d0000000-0000-0000-0000-000000000002"),
                Sku = "SKU-ELEC-002",
                Nombre = "Breaker 2x40A",
                CategoriaId = Guid.Parse("c0000000-0000-0000-0000-000000000002"),
                UnidadMedida = UnidadMedida.Unidad,
                CostoUnitarioUsd = 18.00m,
                StockActual = 0m,
                StockMinimo = 5m,
                NivelPrecaucion = (decimal?)2m,
                StockMaximo = (decimal?)20m,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("d0000000-0000-0000-0000-000000000003"),
                Sku = "SKU-MEC-001",
                Nombre = "Aceite dieléctrico",
                CategoriaId = Guid.Parse("c0000000-0000-0000-0000-000000000003"),
                UnidadMedida = UnidadMedida.Litro,
                CostoUnitarioUsd = 8.75m,
                StockActual = 0m,
                StockMinimo = 10m,
                NivelPrecaucion = (decimal?)5m,
                StockMaximo = (decimal?)40m,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("d0000000-0000-0000-0000-000000000004"),
                Sku = "SKU-MEC-002",
                Nombre = "Empaque de goma",
                CategoriaId = Guid.Parse("c0000000-0000-0000-0000-000000000003"),
                UnidadMedida = UnidadMedida.Unidad,
                CostoUnitarioUsd = 3.20m,
                StockActual = 0m,
                StockMinimo = 30m,
                NivelPrecaucion = (decimal?)null,
                StockMaximo = (decimal?)120m,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("d0000000-0000-0000-0000-000000000005"),
                Sku = "SKU-CONS-001",
                Nombre = "Cinta aislante",
                CategoriaId = Guid.Parse("c0000000-0000-0000-0000-000000000004"),
                UnidadMedida = UnidadMedida.Rollo,
                CostoUnitarioUsd = 1.50m,
                StockActual = 0m,
                StockMinimo = 50m,
                NivelPrecaucion = (decimal?)15m,
                StockMaximo = (decimal?)200m,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("d0000000-0000-0000-0000-000000000006"),
                Sku = "SKU-CONS-002",
                Nombre = "Guantes dieléctricos",
                CategoriaId = Guid.Parse("c0000000-0000-0000-0000-000000000004"),
                UnidadMedida = UnidadMedida.Unidad,
                CostoUnitarioUsd = 25.00m,
                StockActual = 0m,
                StockMinimo = 4m,
                NivelPrecaucion = (decimal?)1m,
                StockMaximo = (decimal?)20m,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            });

    private static void SeedClientes(ModelBuilder modelBuilder)
        => modelBuilder.Entity<Cliente>().HasData(
            new
            {
                Id = Guid.Parse("e0000000-0000-0000-0000-000000000001"),
                RifCedula = "J-12345678-9",
                NombreRazonSocial = "Distribuidora Central, C.A.",
                Telefono = "+58-212-5550303",
                Direccion = "Av. Libertador, Caracas",
                Correo = "contacto@distcentral.com.ve",
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("e0000000-0000-0000-0000-000000000002"),
                RifCedula = "V-18765432-1",
                NombreRazonSocial = "Carlos Pérez",
                Telefono = "+58-414-5550404",
                Direccion = "Calle 5, Maracay",
                Correo = (string?)null,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            });

    private static void SeedTransformadores(ModelBuilder modelBuilder)
        => modelBuilder.Entity<Transformador>().HasData(
            new
            {
                Id = Guid.Parse("f0000000-0000-0000-0000-000000000001"),
                NumeroSerie = "TWP-2026-0001",
                Marca = "Siemens",
                PotenciaKva = 75.00m,
                NumeroFases = 3,
                TensionPrimaria = "13.8 kV",
                TensionSecundaria = "480 V",
                Estado = EstadoTransformador.EnTaller,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("f0000000-0000-0000-0000-000000000002"),
                NumeroSerie = "TWP-2026-0002",
                Marca = "Schneider",
                PotenciaKva = 112.50m,
                NumeroFases = 3,
                TensionPrimaria = "34.5 kV",
                TensionSecundaria = "4160 V",
                Estado = EstadoTransformador.Disponible,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            },
            new
            {
                Id = Guid.Parse("f0000000-0000-0000-0000-000000000003"),
                NumeroSerie = "TWP-2026-0003",
                Marca = "ABB",
                PotenciaKva = 50.00m,
                NumeroFases = 3,
                TensionPrimaria = "13.8 kV",
                TensionSecundaria = "240 V",
                Estado = EstadoTransformador.Reservado,
                IsDeleted = false,
                CreatedAt = FechaSeed,
                UpdatedAt = FechaSeed
            });
}
