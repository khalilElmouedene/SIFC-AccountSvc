using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sifc.AccountSvc.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTableMember : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "MemberAccounts",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "MemberAccounts");
        }
    }
}
