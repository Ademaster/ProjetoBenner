using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoBenner.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusPagToTickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "StatusPag",
                table: "tickets",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatusPag",
                table: "tickets");
        }
    }
}
