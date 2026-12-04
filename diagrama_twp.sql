-- ============================================================================
-- DISEÑO ORIGINAL / HISTÓRICO - NO EJECUTAR
-- ----------------------------------------------------------------------------
-- Este archivo documenta el modelo de datos inicial (análisis y diseño) y se
-- conserva únicamente como referencia histórica. NO refleja el esquema
-- implementado y NO debe ejecutarse para crear la base de datos:
--
--   * conserva Activo/Activa y CreatedBy/UpdatedBy, que ya no existen;
--   * declara "xmin" como columna, nombre reservado por PostgreSQL;
--   * incluye la tabla Ventas y no incluye RegistrosAuditoria;
--   * sus índices no son parciales ni usan los nombres reales.
--
-- El esquema real (borrado lógico con IsDeleted, auditoría UTC y filtros
-- globales) se define en:
--   src/Infrastructure/Persistence/Configurations/*.cs
--   src/Infrastructure/Persistence/Migrations/*.cs
--
-- Para aplicar el esquema real:
--   dotnet ef database update -p src/Infrastructure -s src/Infrastructure
--
-- Para generar un script ejecutable del esquema real:
--   dotnet ef migrations script --idempotent -p src/Infrastructure -s src/Infrastructure -o artifacts/schema.sql
-- ============================================================================

CREATE TABLE "Usuarios" (
  "Id" uuid PRIMARY KEY,
  "Nombre" varchar(150) NOT NULL,
  "Correo" varchar(150) NOT NULL,
  "PasswordHash" varchar(255) NOT NULL,
  "Rol" varchar(20) NOT NULL,
  "Activo" boolean NOT NULL DEFAULT true,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "Proveedores" (
  "Id" uuid PRIMARY KEY,
  "Rif" varchar(20) NOT NULL,
  "RazonSocial" varchar(200) NOT NULL,
  "Telefono" varchar(30),
  "Correo" varchar(150),
  "Direccion" varchar(300),
  "Activo" boolean NOT NULL DEFAULT true,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "Categorias" (
  "Id" uuid PRIMARY KEY,
  "Nombre" varchar(120) NOT NULL,
  "Activa" boolean NOT NULL DEFAULT true,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "Materiales" (
  "Id" uuid PRIMARY KEY,
  "Sku" varchar(50) NOT NULL,
  "Nombre" varchar(200) NOT NULL,
  "CategoriaId" uuid NOT NULL,
  "UnidadMedida" varchar(20) NOT NULL,
  "CostoUnitarioUsd" numeric(18,2) NOT NULL,
  "StockActual" numeric(18,3) NOT NULL DEFAULT 0,
  "StockMinimo" numeric(18,3) NOT NULL DEFAULT 0,
  "NivelPrecaucion" numeric(18,3),
  "Activo" boolean NOT NULL DEFAULT true,
  "xmin" xid,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "Transformadores" (
  "Id" uuid PRIMARY KEY,
  "NumeroSerie" varchar(50) NOT NULL,
  "Marca" varchar(100) NOT NULL,
  "PotenciaKva" numeric(10,2) NOT NULL,
  "NumeroFases" int NOT NULL,
  "TensionPrimaria" varchar(30) NOT NULL,
  "TensionSecundaria" varchar(30) NOT NULL,
  "Estado" varchar(20) NOT NULL,
  "VentaId" uuid,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "Clientes" (
  "Id" uuid PRIMARY KEY,
  "RifCedula" varchar(20) NOT NULL,
  "NombreRazonSocial" varchar(200) NOT NULL,
  "Telefono" varchar(30),
  "Direccion" varchar(300),
  "Correo" varchar(150),
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "OrdenesCompra" (
  "Id" uuid PRIMARY KEY,
  "NumeroOrdenCompra" varchar(20) NOT NULL,
  "ProveedorId" uuid NOT NULL,
  "AdministradorId" uuid NOT NULL,
  "FechaEmision" timestamptz NOT NULL DEFAULT (now()),
  "FechaRecepcion" timestamptz,
  "Estado" varchar(20) NOT NULL,
  "Total" numeric(18,2) NOT NULL DEFAULT 0,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "DetallesOrdenCompra" (
  "Id" uuid PRIMARY KEY,
  "OrdenCompraId" uuid NOT NULL,
  "MaterialId" uuid NOT NULL,
  "CantidadSolicitada" numeric(18,3) NOT NULL,
  "CantidadRecibida" numeric(18,3) NOT NULL DEFAULT 0,
  "CostoUnitarioUsd" numeric(18,2) NOT NULL,
  "Subtotal" numeric(18,2) NOT NULL,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "OrdenesReparacion" (
  "Id" uuid PRIMARY KEY,
  "NumeroOrden" varchar(20) NOT NULL,
  "TransformadorId" uuid NOT NULL,
  "ClienteId" uuid NOT NULL,
  "TecnicoId" uuid NOT NULL,
  "FechaRecepcion" timestamptz NOT NULL DEFAULT (now()),
  "FechaEntrega" timestamptz,
  "MotivoIngreso" varchar(500) NOT NULL,
  "Diagnostico" varchar(1000),
  "Estado" varchar(20) NOT NULL,
  "CostoEstimadoUsd" numeric(18,2) NOT NULL DEFAULT 0,
  "CostoRealUsd" numeric(18,2) NOT NULL DEFAULT 0,
  "PersonaRetira" varchar(200),
  "MotivoAnulacion" varchar(500),
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "ConsumosMaterial" (
  "Id" uuid PRIMARY KEY,
  "OrdenReparacionId" uuid NOT NULL,
  "MaterialId" uuid NOT NULL,
  "Cantidad" numeric(18,3) NOT NULL,
  "CostoUnitarioUsd" numeric(18,2) NOT NULL,
  "Subtotal" numeric(18,2) NOT NULL,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "MovimientosInventario" (
  "Id" uuid PRIMARY KEY,
  "MaterialId" uuid NOT NULL,
  "UsuarioId" uuid NOT NULL,
  "Tipo" varchar(20) NOT NULL,
  "Motivo" varchar(30) NOT NULL,
  "Cantidad" numeric(18,3) NOT NULL,
  "CostoUnitarioUsd" numeric(18,2) NOT NULL,
  "SaldoResultante" numeric(18,3) NOT NULL,
  "Fecha" timestamptz NOT NULL DEFAULT (now()),
  "Referencia" varchar(80),
  "OrdenCompraId" uuid,
  "OrdenReparacionId" uuid,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "Notificaciones" (
  "Id" uuid PRIMARY KEY,
  "UsuarioId" uuid NOT NULL,
  "Fecha" timestamptz NOT NULL DEFAULT (now()),
  "Tipo" varchar(20) NOT NULL,
  "Mensaje" varchar(500) NOT NULL,
  "Leida" boolean NOT NULL DEFAULT false,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "Ventas" (
  "Id" uuid PRIMARY KEY,
  "ClienteId" uuid NOT NULL,
  "Fecha" timestamptz NOT NULL DEFAULT (now()),
  "Descripcion" varchar(500),
  "MontoTotalUsd" numeric(18,2) NOT NULL DEFAULT 0,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE TABLE "HistorialEstados" (
  "Id" uuid PRIMARY KEY,
  "TransformadorId" uuid NOT NULL,
  "UsuarioId" uuid NOT NULL,
  "FechaCambio" timestamptz NOT NULL DEFAULT (now()),
  "EstadoAnterior" varchar(20),
  "EstadoNuevo" varchar(20) NOT NULL,
  "CreatedAt" timestamptz NOT NULL DEFAULT (now()),
  "CreatedBy" varchar(100),
  "UpdatedAt" timestamptz,
  "UpdatedBy" varchar(100),
  "IsDeleted" boolean NOT NULL DEFAULT false
);

CREATE UNIQUE INDEX "ix_usuarios_correo" ON "Usuarios" ("Correo");

CREATE UNIQUE INDEX "ix_proveedores_rif" ON "Proveedores" ("Rif");

CREATE UNIQUE INDEX "ix_proveedores_telefono" ON "Proveedores" ("Telefono");

CREATE UNIQUE INDEX "ix_proveedores_correo" ON "Proveedores" ("Correo");

CREATE UNIQUE INDEX "ix_categorias_nombre" ON "Categorias" ("Nombre");

CREATE UNIQUE INDEX "ix_materiales_sku" ON "Materiales" ("Sku");

CREATE INDEX "ix_materiales_categoria" ON "Materiales" ("CategoriaId");

CREATE INDEX "ix_materiales_activo" ON "Materiales" ("Activo");

CREATE UNIQUE INDEX "ix_transformadores_serie" ON "Transformadores" ("NumeroSerie");

CREATE INDEX "ix_transformadores_venta" ON "Transformadores" ("VentaId");

CREATE INDEX "ix_transformadores_estado" ON "Transformadores" ("Estado");

CREATE UNIQUE INDEX "ix_clientes_rif_cedula" ON "Clientes" ("RifCedula");

CREATE INDEX "ix_clientes_nombre" ON "Clientes" ("NombreRazonSocial");

CREATE UNIQUE INDEX "ix_ordenes_compra_numero" ON "OrdenesCompra" ("NumeroOrdenCompra");

CREATE INDEX "ix_ordenes_compra_proveedor" ON "OrdenesCompra" ("ProveedorId");

CREATE INDEX "ix_ordenes_compra_administrador" ON "OrdenesCompra" ("AdministradorId");

CREATE INDEX "ix_ordenes_compra_estado" ON "OrdenesCompra" ("Estado");

CREATE UNIQUE INDEX "ix_detalles_compra_orden_material" ON "DetallesOrdenCompra" ("OrdenCompraId", "MaterialId");

CREATE INDEX "ix_detalles_compra_orden" ON "DetallesOrdenCompra" ("OrdenCompraId");

CREATE INDEX "ix_detalles_compra_material" ON "DetallesOrdenCompra" ("MaterialId");

CREATE UNIQUE INDEX "ix_ordenes_reparacion_numero" ON "OrdenesReparacion" ("NumeroOrden");

CREATE INDEX "ix_ordenes_reparacion_transformador" ON "OrdenesReparacion" ("TransformadorId");

CREATE INDEX "ix_ordenes_reparacion_cliente" ON "OrdenesReparacion" ("ClienteId");

CREATE INDEX "ix_ordenes_reparacion_tecnico" ON "OrdenesReparacion" ("TecnicoId");

CREATE INDEX "ix_ordenes_reparacion_estado" ON "OrdenesReparacion" ("Estado");

CREATE INDEX "ix_consumos_orden_material" ON "ConsumosMaterial" ("OrdenReparacionId", "MaterialId");

CREATE INDEX "ix_consumos_orden" ON "ConsumosMaterial" ("OrdenReparacionId");

CREATE INDEX "ix_consumos_material" ON "ConsumosMaterial" ("MaterialId");

CREATE INDEX "ix_movimientos_material" ON "MovimientosInventario" ("MaterialId");

CREATE INDEX "ix_movimientos_usuario" ON "MovimientosInventario" ("UsuarioId");

CREATE INDEX "ix_movimientos_orden_compra" ON "MovimientosInventario" ("OrdenCompraId");

CREATE INDEX "ix_movimientos_orden_reparacion" ON "MovimientosInventario" ("OrdenReparacionId");

CREATE INDEX "ix_movimientos_fecha" ON "MovimientosInventario" ("Fecha");

CREATE INDEX "ix_notificaciones_usuario" ON "Notificaciones" ("UsuarioId");

CREATE INDEX "ix_notificaciones_leida" ON "Notificaciones" ("Leida");

CREATE INDEX "ix_notificaciones_fecha" ON "Notificaciones" ("Fecha");

CREATE INDEX "ix_ventas_cliente" ON "Ventas" ("ClienteId");

CREATE INDEX "ix_ventas_fecha" ON "Ventas" ("Fecha");

CREATE INDEX "ix_historial_transformador" ON "HistorialEstados" ("TransformadorId");

CREATE INDEX "ix_historial_fecha" ON "HistorialEstados" ("FechaCambio");

COMMENT ON TABLE "Usuarios" IS 'Herencia UML Administrador/Tecnico resuelta como TPH: una tabla con discriminador Rol. El actor Sistema no inicia sesión.';

COMMENT ON COLUMN "Usuarios"."Correo" IS 'Único filtrado WHERE "IsDeleted" = false AND "Activo" = true';

COMMENT ON COLUMN "Usuarios"."PasswordHash" IS 'Nunca se almacena la contraseña en texto plano';

COMMENT ON COLUMN "Usuarios"."Rol" IS 'Administrador | Tecnico';

COMMENT ON TABLE "Proveedores" IS 'Maestra. Proveedor de materiales y origen de las órdenes de compra.';

COMMENT ON COLUMN "Proveedores"."Rif" IS 'Único filtrado WHERE "IsDeleted" = false AND "Activo" = true';

COMMENT ON COLUMN "Proveedores"."Telefono" IS 'Único filtrado cuando no es null';

COMMENT ON COLUMN "Proveedores"."Correo" IS 'Único filtrado cuando no es null';

COMMENT ON TABLE "Categorias" IS 'Maestra. Incluye la categoría general "Otros" para reasignar materiales al desactivar una categoría.';

COMMENT ON COLUMN "Categorias"."Nombre" IS 'Único filtrado WHERE "IsDeleted" = false AND "Activa" = true';

COMMENT ON TABLE "Materiales" IS 'Maestra con stock. El proveedor se relaciona mediante OrdenCompra, no directamente con el material.';

COMMENT ON COLUMN "Materiales"."Sku" IS 'Único filtrado WHERE "IsDeleted" = false AND "Activo" = true';

COMMENT ON COLUMN "Materiales"."UnidadMedida" IS 'Unidad | Kilogramo | Metro | Litro | Rollo';

COMMENT ON COLUMN "Materiales"."NivelPrecaucion" IS 'Umbral amarillo del semáforo; si es null se usa 1.5 × StockMinimo';

COMMENT ON COLUMN "Materiales"."xmin" IS 'Token de concurrencia optimista de PostgreSQL';

COMMENT ON TABLE "Transformadores" IS 'Ficha técnica y hoja de vida. Un transformador puede tener muchas órdenes, pero solo una activa.';

COMMENT ON COLUMN "Transformadores"."NumeroSerie" IS 'Único filtrado WHERE "IsDeleted" = false';

COMMENT ON COLUMN "Transformadores"."PotenciaKva" IS 'Debe ser mayor que 0';

COMMENT ON COLUMN "Transformadores"."NumeroFases" IS '1 = monofásico, 3 = trifásico';

COMMENT ON COLUMN "Transformadores"."Estado" IS 'EnTaller | Disponible | Reservado | Vendido';

COMMENT ON COLUMN "Transformadores"."VentaId" IS 'FK a Ventas; null mientras no se venda';

COMMENT ON TABLE "Clientes" IS 'Persona natural o jurídica. RIF/cédula inmutable; el historial se obtiene de órdenes y ventas.';

COMMENT ON COLUMN "Clientes"."RifCedula" IS 'Único filtrado WHERE "IsDeleted" = false';

COMMENT ON TABLE "OrdenesCompra" IS 'No altera stock hasta la recepción física. La entrada se registra en MovimientosInventario.';

COMMENT ON COLUMN "OrdenesCompra"."NumeroOrdenCompra" IS 'Formato OC-2026-0001. Único filtrado.';

COMMENT ON COLUMN "OrdenesCompra"."AdministradorId" IS 'Usuario con Rol = Administrador';

COMMENT ON COLUMN "OrdenesCompra"."Estado" IS 'Pendiente | Aprobada | Recibida | Cancelada';

COMMENT ON COLUMN "OrdenesCompra"."Total" IS 'Total en USD; se conserva como histórico';

COMMENT ON TABLE "DetallesOrdenCompra" IS 'Clase de asociación OrdenCompra-Material. Una fila por material; sin duplicados sin agrupar.';

COMMENT ON TABLE "OrdenesReparacion" IS 'Transaccional. Una sola orden activa por transformador: índice único parcial WHERE Estado NOT IN (Entregado, Anulada) AND IsDeleted = false.';

COMMENT ON COLUMN "OrdenesReparacion"."NumeroOrden" IS 'Formato OR-2026-0001. Único filtrado.';

COMMENT ON COLUMN "OrdenesReparacion"."TecnicoId" IS 'Usuario con Rol = Tecnico asignado';

COMMENT ON COLUMN "OrdenesReparacion"."Estado" IS 'Recibido | Diagnosticado | PendienteAprobacion | EnReparacion | EnPruebas | ListoParaEntrega | Entregado | Anulada';

COMMENT ON COLUMN "OrdenesReparacion"."CostoRealUsd" IS 'Se actualiza con la suma de ConsumosMaterial.Subtotal';

COMMENT ON TABLE "ConsumosMaterial" IS 'Clase de asociación OrdenReparacion-Material. Cada consumo conserva el costo del momento; el efecto en stock se registra en MovimientosInventario.';

COMMENT ON TABLE "MovimientosInventario" IS 'Kardex append-only. No se edita ni se borra; corrección = Ajuste. El stock actual se valida contra SaldoResultante.';

COMMENT ON COLUMN "MovimientosInventario"."UsuarioId" IS 'Técnico que registra el movimiento';

COMMENT ON COLUMN "MovimientosInventario"."Tipo" IS 'Entrada | Salida | Ajuste';

COMMENT ON COLUMN "MovimientosInventario"."Motivo" IS 'Compra | VentaDirecta | ConsumoReparacion | Ajuste | Otro';

COMMENT ON COLUMN "MovimientosInventario"."Cantidad" IS 'Entrada/Salida positiva; Ajuste puede ser positivo o negativo';

COMMENT ON COLUMN "MovimientosInventario"."SaldoResultante" IS 'Stock después del movimiento; se calcula dentro de la transacción';

COMMENT ON COLUMN "MovimientosInventario"."Referencia" IS 'Factura, número de orden de compra o de reparación';

COMMENT ON COLUMN "MovimientosInventario"."IsDeleted" IS 'Siempre false: el Kardex es append-only';

COMMENT ON TABLE "Notificaciones" IS 'Generadas por el actor Sistema: alertas de stock y cambios de estado de reparación.';

COMMENT ON COLUMN "Notificaciones"."Tipo" IS 'StockBajo | CambioEstado | General';

COMMENT ON TABLE "Ventas" IS 'Venta de transformadores. El detalle se obtiene de Transformadores.VentaId; una venta agrupa varios equipos serializados.';

COMMENT ON TABLE "HistorialEstados" IS 'Hoja de vida: composición Transformador-HistorialEstado. Nunca se elimina; conserva la trazabilidad de estados.';

COMMENT ON COLUMN "HistorialEstados"."UsuarioId" IS 'Usuario que registra el cambio';

COMMENT ON COLUMN "HistorialEstados"."EstadoAnterior" IS 'null en el alta del transformador';

COMMENT ON COLUMN "HistorialEstados"."EstadoNuevo" IS 'EnTaller | Disponible | Reservado | Vendido';

ALTER TABLE "Materiales" ADD FOREIGN KEY ("CategoriaId") REFERENCES "Categorias" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "OrdenesCompra" ADD FOREIGN KEY ("ProveedorId") REFERENCES "Proveedores" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "OrdenesCompra" ADD FOREIGN KEY ("AdministradorId") REFERENCES "Usuarios" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "DetallesOrdenCompra" ADD FOREIGN KEY ("OrdenCompraId") REFERENCES "OrdenesCompra" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "DetallesOrdenCompra" ADD FOREIGN KEY ("MaterialId") REFERENCES "Materiales" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "OrdenesReparacion" ADD FOREIGN KEY ("TransformadorId") REFERENCES "Transformadores" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "OrdenesReparacion" ADD FOREIGN KEY ("ClienteId") REFERENCES "Clientes" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "OrdenesReparacion" ADD FOREIGN KEY ("TecnicoId") REFERENCES "Usuarios" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "ConsumosMaterial" ADD FOREIGN KEY ("OrdenReparacionId") REFERENCES "OrdenesReparacion" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "ConsumosMaterial" ADD FOREIGN KEY ("MaterialId") REFERENCES "Materiales" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "MovimientosInventario" ADD FOREIGN KEY ("MaterialId") REFERENCES "Materiales" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "MovimientosInventario" ADD FOREIGN KEY ("UsuarioId") REFERENCES "Usuarios" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "MovimientosInventario" ADD FOREIGN KEY ("OrdenCompraId") REFERENCES "OrdenesCompra" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "MovimientosInventario" ADD FOREIGN KEY ("OrdenReparacionId") REFERENCES "OrdenesReparacion" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "Notificaciones" ADD FOREIGN KEY ("UsuarioId") REFERENCES "Usuarios" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "Ventas" ADD FOREIGN KEY ("ClienteId") REFERENCES "Clientes" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "Transformadores" ADD FOREIGN KEY ("VentaId") REFERENCES "Ventas" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "HistorialEstados" ADD FOREIGN KEY ("TransformadorId") REFERENCES "Transformadores" ("Id") DEFERRABLE INITIALLY IMMEDIATE;

ALTER TABLE "HistorialEstados" ADD FOREIGN KEY ("UsuarioId") REFERENCES "Usuarios" ("Id") DEFERRABLE INITIALLY IMMEDIATE;
