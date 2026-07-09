using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FireFlySOC.Migrations
{
    /// <inheritdoc />
    public partial class AgregarHistoricoResidual : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ResidualSnapshots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RiesgoInherente = table.Column<int>(type: "int", nullable: false),
                    RiesgoResidual = table.Column<int>(type: "int", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResidualSnapshots", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ResidualSnapshots_RiskId",
                table: "ResidualSnapshots",
                column: "RiskId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResidualSnapshots");
        }
    }
}
