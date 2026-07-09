using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FireFlySOC.Migrations
{
    /// <inheritdoc />
    public partial class AgregarMetodologiaMonitoreo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FrecuenciaMonitoreo",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ResponsableMonitoreo",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEsperadaResolucion",
                table: "Controls",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaInicio",
                table: "Controls",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaMonitoreo",
                table: "Controls",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ResultadoEsperado",
                table: "Controls",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FrecuenciaMonitoreo",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "ResponsableMonitoreo",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "FechaEsperadaResolucion",
                table: "Controls");

            migrationBuilder.DropColumn(
                name: "FechaInicio",
                table: "Controls");

            migrationBuilder.DropColumn(
                name: "FechaMonitoreo",
                table: "Controls");

            migrationBuilder.DropColumn(
                name: "ResultadoEsperado",
                table: "Controls");
        }
    }
}
