# Transformadores Wilfredo Pérez

Sistema de gestión de inventario, compras y órdenes de reparación de transformadores eléctricos.

**Cliente:** Transformadores Wilfredo Pérez (`RIF: V-10179013-0`)
**Institución:** UNET — Desarrollo de Aplicaciones Web
**Equipo:** Luis Omaña, Moises Becerra, Lahian Perez

## Alcance (Fases 1 y 2)

- **Fase 1:** dominio, reglas de negocio, API base y estándar RFC 7807.
- **Fase 2:** persistencia con EF Core + PostgreSQL, migraciones, seeding y concurrencia optimista.

El sistema centraliza inventario de materiales, órdenes de compra, transformadores, órdenes de reparación con consumo real de insumos, Kardex y auditoría. Ventas, reportes y dashboard quedan fuera de Fases 1–2.

## Stack

| Capa | Tecnología |
|---|---|
| Backend | .NET 10 (Onion / Clean Architecture) |
| Persistencia | EF Core 10 + PostgreSQL 15 |
| Frontend (Fase 4) | React 18+ / Vite / Tailwind CSS |
| Pruebas (Fase 4) | xUnit + Moq |

## Estructura

```text
src/Core.Domain          Entidades, enums, excepciones (sin dependencias externas)
src/Core.Application     Servicios, DTOs, interfaces y reglas de negocio
src/Infrastructure       EF Core, PostgreSQL y repositorios
src/Presentation.API     Controladores, DI y ExceptionMiddleware
docs/                    Plan de implementación y diagrama ER (local, no versionado)
```

La regla de dependencia apunta siempre hacia `Core.Domain`.

## Requisitos

- .NET SDK 10.x
- Docker (para PostgreSQL 15)
- EF CLI: `dotnet tool install --global dotnet-ef`

## Cómo ejecutar

```powershell
# 1. Base de datos
docker compose up -d db

# 2. Migraciones y datos iniciales
dotnet ef database update -p src/Infrastructure -s src/Infrastructure

# 3. API (en Development aplica migraciones y siembra datos de demostración)
dotnet run --project src/Presentation.API
```

Swagger queda disponible en la URL que indique la consola (`/swagger`).

## Endpoints principales (Fases 1–2)

| Recurso | Rutas |
|---|---|
| Categorías | `/api/categorias` |
| Proveedores | `/api/proveedores` |
| Clientes | `/api/clientes` |
| Materiales | `/api/materiales` · `/api/materiales/{id}/kardex` |
| Inventario | `/api/inventario/entradas` · `/salidas` · `/ajustes` · `/consumos` |
| Transformadores | `/api/transformadores` · `/{id}/estado` · `/{id}/historial` |
| Órdenes de reparación | `/api/ordenes` · `/{id}/estado` · `/{id}/anular` · `/{id}/entregar` · `/{id}/consumos` |
| Diagnóstico (solo Development) | `/api/diagnostics/error` · `/not-found` · `/validation` · `/conflict` · `/business-rule` · `/forbidden` |

Los `DELETE` de maestros son borrados lógicos (`IsDeleted = true`), no borrados físicos: el registro se oculta mediante un filtro global de EF Core y conserva su historial. Los errores responden `application/problem+json`.

## Documentación

El plan de implementación, el diagrama ER y la documentación del profesor se mantienen **en local y no se versionan** (`docs/` y `propuesta/`, excluidos en `.gitignore`).

El archivo `diagrama_twp.sql` de la raíz se conserva como **diseño histórico** y no es ejecutable. El esquema real se define en las migraciones de EF Core (`src/Infrastructure/Persistence/Migrations`) y se aplica con `dotnet ef database update`.

## Estado

Bloques 0, 1, 2a (dominio y servicios), 2b (persistencia) y 2c (API: controladores, middleware RFC 7807, DI y Swagger) completados. El borrado lógico (`IsDeleted`) y la auditoría UTC (`CreatedAt`/`UpdatedAt`) están integrados en el dominio, la aplicación y la persistencia.
