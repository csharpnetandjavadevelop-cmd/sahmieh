using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class Add_IsDeleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "SubPeriods",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Sarfasls",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Periods",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OrganSarfasls",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Organs",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "SubPeriods");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Sarfasls");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Periods");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OrganSarfasls");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Organs");
        }
    }
}
