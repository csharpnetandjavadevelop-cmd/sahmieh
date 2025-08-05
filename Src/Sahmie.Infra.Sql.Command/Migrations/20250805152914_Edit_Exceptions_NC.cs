using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class Edit_Exceptions_NC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Exceptions_Description",
                table: "Exceptions");

            migrationBuilder.DropIndex(
                name: "IX_Exceptions_NationalCode",
                table: "Exceptions");

            migrationBuilder.CreateIndex(
                name: "IX_Exceptions_Description",
                table: "Exceptions",
                column: "Description");

            migrationBuilder.CreateIndex(
                name: "IX_Exceptions_NationalCode",
                table: "Exceptions",
                column: "NationalCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Exceptions_Description",
                table: "Exceptions");

            migrationBuilder.DropIndex(
                name: "IX_Exceptions_NationalCode",
                table: "Exceptions");

            migrationBuilder.CreateIndex(
                name: "IX_Exceptions_Description",
                table: "Exceptions",
                column: "Description",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Exceptions_NationalCode",
                table: "Exceptions",
                column: "NationalCode",
                unique: true);
        }
    }
}
