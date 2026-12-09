using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStockMaximoToMaterial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "StockMaximo",
                table: "Materiales",
                type: "numeric(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000001"),
                column: "StockMaximo",
                value: 100m);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000002"),
                column: "StockMaximo",
                value: 20m);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000003"),
                column: "StockMaximo",
                value: 40m);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000004"),
                column: "StockMaximo",
                value: 120m);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000005"),
                column: "StockMaximo",
                value: 200m);

            migrationBuilder.UpdateData(
                table: "Materiales",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-000000000006"),
                column: "StockMaximo",
                value: 20m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StockMaximo",
                table: "Materiales");
        }
    }
}
