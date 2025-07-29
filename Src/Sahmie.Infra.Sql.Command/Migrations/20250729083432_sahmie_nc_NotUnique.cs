using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class sahmie_nc_NotUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sahmies_NationalCode",
                table: "Sahmies");

            migrationBuilder.CreateIndex(
                name: "IX_Sahmies_NationalCode",
                table: "Sahmies",
                column: "NationalCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sahmies_NationalCode",
                table: "Sahmies");

            migrationBuilder.CreateIndex(
                name: "IX_Sahmies_NationalCode",
                table: "Sahmies",
                column: "NationalCode",
                unique: true);
        }
    }
}
