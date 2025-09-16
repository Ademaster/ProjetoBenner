using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoBenner.Migrations
{
    /// <inheritdoc />
    public partial class RemoveVHParFromtabpreco : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VHPar",
                table: "tabpreco");

            migrationBuilder.AlterColumn<decimal>(
                name: "ValorPag",
                table: "tickets",
                type: "decimal(10,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "ValorPag",
                table: "tickets",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)");

            migrationBuilder.AddColumn<double>(
                name: "VHPar",
                table: "tabpreco",
                type: "double",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
