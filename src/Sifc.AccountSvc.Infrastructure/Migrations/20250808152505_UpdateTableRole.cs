using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sifc.AccountSvc.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTableRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Groupe",
                table: "Roles",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Groupe",
                table: "Roles");
        }
    }
}
