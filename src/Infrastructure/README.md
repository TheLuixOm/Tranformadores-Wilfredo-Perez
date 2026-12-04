# Infrastructure — persistencia PostgreSQL

Capa de persistencia del proyecto (EF Core 10 + Npgsql 10 + PostgreSQL 15). Implementa las
interfaces de `Core.Application` y concentra el acceso a datos.

## Cableado en la API

```csharp
builder.Services.AddInfrastructure(builder.Configuration);

// Solo Development: aplica migraciones y siembra datos de demostración (idempotente).
if (app.Environment.IsDevelopment())
{
    await app.Services.MigrateAndSeedDevelopmentAsync();
}
```

`AddInfrastructure` registra `AppDbContext`, `IUnitOfWork` y los diez repositorios. Requiere la
cadena de conexión `Default` (ya existe en `appsettings.Development.json`).

## Migraciones

El proyecto `Presentation.API` no referencia `Microsoft.EntityFrameworkCore.Design`, por eso los
comandos usan `src/Infrastructure` como proyecto de arranque. `AppDbContextFactory` toma la cadena
de conexión de `TWP_CONNECTION` o, por defecto, la de Docker Compose.

```powershell
docker compose up -d db

dotnet ef database update -p src/Infrastructure -s src/Infrastructure

dotnet ef migrations add NombreMigracion -p src/Infrastructure -s src/Infrastructure -o Persistence/Migrations

dotnet ef migrations script --idempotent -p src/Infrastructure -s src/Infrastructure -o artifacts/schema.sql
```

Si C agrega `Microsoft.EntityFrameworkCore.Design` a `Presentation.API`, puede usar
`-s src/Presentation.API` sin cambiar nada más.

El proyecto mantiene **una sola migración** (`InitialCreate`) que refleja el esquema actual completo:
borrado lógico con `IsDeleted`, auditoría UTC (`CreatedAt`/`UpdatedAt` en `timestamp with time zone`),
índices únicos parciales por `"IsDeleted" = false` y filtros globales. No hay migraciones históricas
que renombren columnas: el esquema se crea directamente en su estado final.

## Datos sembrados

`HasData` (dentro de la migración) siembra catálogos y usuarios:

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin@twp.local` | `Admin123!` | Administrador |
| `tecnico@twp.local` | `Tecnico123!` | Técnico |
| `sistema@twp.local` | credencial aleatoria (solo usuario de sistema) | Administrador |

Formato del hash: `PBKDF2-SHA256$iteraciones$saltBase64$hashBase64`. Son credenciales de
desarrollo; deben reemplazarse antes de producción.

`DemoSeeder` (solo Development, idempotente) crea tres entradas de stock y una orden en
`EnReparacion`, usando el repositorio real y las secuencias reales. Así el Kardex cuadra y la demo
no arranca vacía. No se siembran consumos ni notificaciones: eso se demuestra en vivo.

## Borrado lógico y auditoría UTC

- `BaseEntity` define `Id`, `CreatedAt`, `UpdatedAt` e `IsDeleted`. Las 14 entidades heredan de ella.
- Los `DELETE` de la API no ejecutan `DELETE` físico: el servicio marca `IsDeleted = true` y
  `SaveChangesAsync` lo persiste como `UPDATE`.
- Cada configuración aplica `HasQueryFilter(e => !e.IsDeleted)`, por lo que las consultas normales
  excluyen los registros borrados. Para restaurar o auditar un registro borrado hay que usar
  `IgnoreQueryFilters()` de forma explícita.
- `AppDbContext.SaveChangesAsync` marca `CreatedAt`/`UpdatedAt` con `DateTime.UtcNow` (estado
  `Added`) y solo `UpdatedAt` (estado `Modified`). Además convierte cualquier `EntityState.Deleted`
  en borrado lógico, como red de seguridad.
- Las columnas son `timestamp with time zone`; la base de datos no es la fuente de verdad de las
  fechas. El `DEFAULT now()` de la migración solo rellena filas que ya existían.
- `Repository<T>.GetByIdAsync` usa `FirstOrDefaultAsync` en lugar de `FindAsync`, porque `Find`
  ignora los filtros globales.

## Reglas de persistencia

- `Material` usa la columna de sistema `xmin` como token de concurrencia. **No** existe columna
  física `xmin` ni `Version` en la tabla; la migración escribe `WHERE xmin = @original`.
- `IUnitOfWork.SaveChangesAsync` es el único punto de guardado. Los repositorios solo preparan
  cambios; `RegistrarMovimientoAtomicoAsync` no hace `SaveChanges` ni abre transacciones. A debe
  llamar a `SaveChangesAsync` una sola vez al final de la operación.
- `SaveChangesAsync` traduce:
  - `DbUpdateConcurrencyException` → `ConflictException` (HTTP 409).
  - PostgreSQL `23505` (unique) → `ConflictException` (409).
  - PostgreSQL `23503` (FK) → `ConflictException` (409).
- **No hay reintentos automáticos.** Un conflicto se informa a la API para que el cliente decida.
- Los índices únicos son parciales por `"IsDeleted" = false`: una clave puede reutilizarse tras el
  borrado lógico. Restaurar el registro antiguo mientras el nuevo sigue vigente devuelve 409.
- `OrdenesReparacion` tiene un índice único parcial sobre `TransformadorId` para garantizar una
  sola orden activa (estado distinto de `Entregado`/`Anulada` y `"IsDeleted" = false`).
- `RegistrosAuditoria.ValoresAnteriores` y `ValoresNuevos` se guardan como `jsonb`.

## Secuencias de numeración

| Secuencia | Uso |
|---|---|
| `movimiento_documento_seq` | `MovimientoInventario.NumeroDocumento` → `MOV-{yyyy}-{000000}` (generado por el repositorio) |
| `orden_reparacion_seq` | Disponible para que Application/C generen `OrdenReparacion.NumeroOrden` |
| `orden_compra_seq` | Disponible para futuras órdenes de compra |

## Verificación rápida

```powershell
dotnet build TransformadoresWP.slnx

docker compose down -v
docker compose up -d db
dotnet ef database update -p src/Infrastructure -s src/Infrastructure
```

Comprobar en PostgreSQL:

```sql
SELECT indexname, indexdef FROM pg_indexes WHERE schemaname = 'public' ORDER BY indexname;
SELECT xmin, "Sku" FROM "Materiales";            -- xmin accesible, sin columna creada
SELECT * FROM information_schema.columns
WHERE table_name = 'Materiales' AND column_name = 'xmin'; -- 0 filas

-- Soft delete y auditoría
SELECT "Sku", "IsDeleted", "CreatedAt", "UpdatedAt" FROM "Materiales";
SELECT column_name, column_default FROM information_schema.columns
WHERE table_name = 'Materiales' AND column_name IN ('CreatedAt', 'UpdatedAt'); -- sin DEFAULT
```
