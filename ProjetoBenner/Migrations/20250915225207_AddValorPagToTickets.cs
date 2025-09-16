using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoBenner.Migrations
{
    /// <inheritdoc />
    public partial class AddValorPagToTickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ValorPag",
                table: "tickets",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ValorPag",
                table: "tickets");
        }
    }
}
