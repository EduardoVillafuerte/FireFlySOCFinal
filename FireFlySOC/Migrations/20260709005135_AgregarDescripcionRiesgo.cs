using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FireFlySOC.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDescripcionRiesgo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DescripcionRiesgo",
                table: "Risks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescripcionRiesgo",
                table: "Risks");
        }
    }
}
