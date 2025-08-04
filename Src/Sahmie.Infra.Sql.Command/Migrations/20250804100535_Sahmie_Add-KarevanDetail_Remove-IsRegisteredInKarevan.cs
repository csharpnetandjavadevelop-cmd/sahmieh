using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class Sahmie_AddKarevanDetail_RemoveIsRegisteredInKarevan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRegisteredInKarevan",
                table: "Sahmies");

            migrationBuilder.AddColumn<string>(
                name: "KarevanDetail",
                table: "Sahmies",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KarevanDetail",
                table: "Sahmies");

            migrationBuilder.AddColumn<bool>(
                name: "IsRegisteredInKarevan",
                table: "Sahmies",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
