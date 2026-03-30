using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sifc.AccountSvc.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTableRoleAjouteField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSystemGenerated",
                table: "Roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSystemGenerated",
                table: "Roles");
        }
    }
}
