using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDeleteAndAuditTimestamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Transformadores_NumeroSerie",
                table: "Transformadores");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_Correo",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_Rif",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_Telefono",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesReparacion_TransformadorId",
                table: "OrdenesReparacion");

            migrationBuilder.DropIndex(
                name: "IX_Materiales_Sku",
                table: "Materiales");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_RifCedula",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_Nombre",
                table: "Categorias");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Usuarios",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Transformadores",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Proveedores",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Materiales",
                newName: "IsDeleted");

            migrationBuilder.RenameIndex(
                name: "IX_Materiales_Activo",
                table: "Materiales",
                newName: "IX_Materiales_IsDeleted");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Clientes",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "Activa",
                table: "Categorias",
                newName: "IsDeleted");

            // Activo/Activa significaba "vigente" (true = activo); IsDeleted es lo contrario.
            // El renombrado conserva los valores, así que hay que invertirlos.
            migrationBuilder.Sql(
                "UPDATE \"Usuarios\" SET \"IsDeleted\" = NOT \"IsDeleted\";" +
                "UPDATE \"Transformadores\" SET \"IsDeleted\" = NOT \"IsDeleted\";" +
                "UPDATE \"Proveedores\" SET \"IsDeleted\" = NOT \"IsDeleted\";" +
                "UPDATE \"Materiales\" SET \"IsDeleted\" = NOT \"IsDeleted\";" +
                "UPDATE \"Clientes\" SET \"IsDeleted\" = NOT \"IsDeleted\";" +
                "UPDATE \"Categorias\" SET \"IsDeleted\" = NOT \"IsDeleted\";");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Usuarios",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Usuarios",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Transformadores",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Transformadores",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "RegistrosAuditoria",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "RegistrosAuditoria",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "RegistrosAuditoria",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Proveedores",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Proveedores",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "OrdenesReparacion",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OrdenesReparacion",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "OrdenesReparacion",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "OrdenesCompra",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OrdenesCompra",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "OrdenesCompra",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Notificaciones",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Notificaciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Notificaciones",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "MovimientosInventario",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "MovimientosInventario",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "MovimientosInventario",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Materiales",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Materiales",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "HistorialEstados",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "HistorialEstados",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "HistorialEstados",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "DetallesOrdenCompra",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "DetallesOrdenCompra",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "DetallesOrdenCompra",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ConsumosMaterial",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ConsumosMaterial",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "ConsumosMaterial",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Clientes",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Clientes",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Categorias",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Categorias",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            // Las fechas se marcan en código; el DEFAULT now() solo sirve para rellenar filas existentes.
            migrationBuilder.Sql(
                "ALTER TABLE \"Usuarios\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"Transformadores\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"RegistrosAuditoria\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"Proveedores\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"OrdenesReparacion\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"OrdenesCompra\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"Notificaciones\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"MovimientosInventario\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"Materiales\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"HistorialEstados\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"DetallesOrdenCompra\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"ConsumosMaterial\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"Clientes\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;" +
                "ALTER TABLE \"Categorias\" ALTER COLUMN \"CreatedAt\" DROP DEFAULT, ALTER COLUMN \"UpdatedAt\" DROP DEFAULT;");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000006"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Transformadores",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Transformadores",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Transformadores",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedAt", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Transformadores_NumeroSerie",
                table: "Transformadores",
                column: "NumeroSerie",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_Correo",
                table: "Proveedores",
                column: "Correo",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_Rif",
                table: "Proveedores",
                column: "Rif",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_Telefono",
                table: "Proveedores",
                column: "Telefono",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesReparacion_TransformadorId",
                table: "OrdenesReparacion",
                column: "TransformadorId",
                unique: true,
                filter: "\"Estado\" NOT IN ('Entregado', 'Anulada') AND \"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Materiales_Sku",
                table: "Materiales",
                column: "Sku",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_RifCedula",
                table: "Clientes",
                column: "RifCedula",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_Nombre",
                table: "Categorias",
                column: "Nombre",
                unique: true,
                filter: "\"IsDeleted\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Transformadores_NumeroSerie",
                table: "Transformadores");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_Correo",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_Rif",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_Telefono",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesReparacion_TransformadorId",
                table: "OrdenesReparacion");

            migrationBuilder.DropIndex(
                name: "IX_Materiales_Sku",
                table: "Materiales");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_RifCedula",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_Nombre",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Transformadores");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Transformadores");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "RegistrosAuditoria");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "RegistrosAuditoria");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "RegistrosAuditoria");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "OrdenesReparacion");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OrdenesReparacion");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "OrdenesReparacion");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "OrdenesCompra");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OrdenesCompra");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "OrdenesCompra");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Notificaciones");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Notificaciones");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Notificaciones");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "MovimientosInventario");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "MovimientosInventario");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "MovimientosInventario");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Materiales");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Materiales");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "HistorialEstados");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "HistorialEstados");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "HistorialEstados");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "DetallesOrdenCompra");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "DetallesOrdenCompra");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "DetallesOrdenCompra");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ConsumosMaterial");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ConsumosMaterial");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "ConsumosMaterial");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Categorias");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Usuarios",
                newName: "Activo");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Transformadores",
                newName: "Activo");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Proveedores",
                newName: "Activo");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Materiales",
                newName: "Activo");

            migrationBuilder.RenameIndex(
                name: "IX_Materiales_IsDeleted",
                table: "Materiales",
                newName: "IX_Materiales_Activo");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Clientes",
                newName: "Activo");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Categorias",
                newName: "Activa");

            // Restaura la semántica anterior: Activo/Activa = NOT IsDeleted.
            migrationBuilder.Sql(
                "UPDATE \"Usuarios\" SET \"Activo\" = NOT \"Activo\";" +
                "UPDATE \"Transformadores\" SET \"Activo\" = NOT \"Activo\";" +
                "UPDATE \"Proveedores\" SET \"Activo\" = NOT \"Activo\";" +
                "UPDATE \"Materiales\" SET \"Activo\" = NOT \"Activo\";" +
                "UPDATE \"Clientes\" SET \"Activo\" = NOT \"Activo\";" +
                "UPDATE \"Categorias\" SET \"Activa\" = NOT \"Activa\";");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000001"),
                column: "Activa",
                value: true);

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000002"),
                column: "Activa",
                value: true);

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000003"),
                column: "Activa",
                value: true);

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-000000000004"),
                column: "Activa",
                value: true);

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000001"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-0000-0000-000000000002"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000001"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000002"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000003"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000004"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000005"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000006"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000001"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-000000000002"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Transformadores",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-000000000001"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Transformadores",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-000000000002"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Transformadores",
                keyColumn: "Id",
                keyValue: new Guid("f0000000-0000-0000-0000-000000000003"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000001"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000002"),
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-000000000003"),
                column: "Activo",
                value: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true,
                filter: "\"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_Transformadores_NumeroSerie",
                table: "Transformadores",
                column: "NumeroSerie",
                unique: true,
                filter: "\"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_Correo",
                table: "Proveedores",
                column: "Correo",
                unique: true,
                filter: "\"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_Rif",
                table: "Proveedores",
                column: "Rif",
                unique: true,
                filter: "\"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_Telefono",
                table: "Proveedores",
                column: "Telefono",
                unique: true,
                filter: "\"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesReparacion_TransformadorId",
                table: "OrdenesReparacion",
                column: "TransformadorId",
                unique: true,
                filter: "\"Estado\" NOT IN ('Entregado', 'Anulada')");

            migrationBuilder.CreateIndex(
                name: "IX_Materiales_Sku",
                table: "Materiales",
                column: "Sku",
                unique: true,
                filter: "\"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_RifCedula",
                table: "Clientes",
                column: "RifCedula",
                unique: true,
                filter: "\"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_Nombre",
                table: "Categorias",
                column: "Nombre",
                unique: true,
                filter: "\"Activa\" = true");
        }
    }
}
