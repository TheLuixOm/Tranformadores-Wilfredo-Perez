# Transformadores Wilfredo Pérez

Sistema integral de gestión de inventario, reparación y venta de transformadores eléctricos.

**Cliente:** Transformadores Wilfredo Pérez (`RIF: V-10179013-0`)
**Institución:** UNET — Desarrollo de Aplicaciones Web
**Equipo:** Luis Omaña, Moises Becerra, Lahian Perez

## Alcance (Fases 1 y 2)

- **Fase 1:** dominio, reglas de negocio, API base y estándar RFC 7807.
- **Fase 2:** persistencia con EF Core + PostgreSQL, migraciones, seeding y concurrencia optimista.

El sistema centraliza inventario de materiales, transformadores terminados, órdenes de reparación con consumo real de insumos, Kardex, ventas y reportes (estos últimos en fases posteriores).

## Stack

| Capa | Tecnología |
|---|---|
| Backend | .NET 10 (Onion / Clean Architecture) |
| Persistencia | EF Core 10 + PostgreSQL 15 |
| Frontend (Fase 4) | React 18+ / Vite / Tailwind CSS |
| Pruebas | xUnit |

## Estructura

```text
src/Core.Domain          Entidades, enums, excepciones (sin dependencias externas)
src/Core.Application     Servicios, DTOs, interfaces y reglas RBAC/IDOR
src/Infrastructure       EF Core, PostgreSQL, repositorios, exportadores
src/Presentation.API     Controladores, JWT, ExceptionMiddleware
tests/Core.Domain.Tests  Pruebas unitarias de dominio
docs/                    Plan de implementación y diagrama ER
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
dotnet ef database update -p src/Infrastructure -s src/Presentation.API

# 3. API
dotnet run --project src/Presentation.API
```

Swagger queda disponible en la URL que indique la consola (`/swagger`).

## Documentación

El plan de implementación, el diagrama ER y la documentación del profesor se mantienen **en local y no se versionan** (`docs/` y `propuesta/`, excluidos en `.gitignore`).

## Estado

Bootstrap del proyecto (Bloque 0) completado: solución, capas, configuración base, contenedor de PostgreSQL y control de versiones.
