using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class remove_kargroupid_from_sarfasl_Add_sahmie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KargroupId",
                table: "Sarfasls");

            migrationBuilder.AddColumn<long>(
                name: "KargroupId",
                table: "Sahmies",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KargroupId",
                table: "Sahmies");

            migrationBuilder.AddColumn<long>(
                name: "KargroupId",
                table: "Sarfasls",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
