using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FireFlySOC.Migrations
{
    /// <inheritdoc />
    public partial class AgregarEmpresas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmpresaId",
                table: "Assets",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Responsable",
                table: "Assets",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Empresas",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Sector = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ResponsableCuenta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Assets_EmpresaId",
                table: "Assets",
                column: "EmpresaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Empresas_EmpresaId",
                table: "Assets",
                column: "EmpresaId",
                principalTable: "Empresas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Empresas_EmpresaId",
                table: "Assets");

            migrationBuilder.DropTable(
                name: "Empresas");

            migrationBuilder.DropIndex(
                name: "IX_Assets_EmpresaId",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "Responsable",
                table: "Assets");
        }
    }
}
