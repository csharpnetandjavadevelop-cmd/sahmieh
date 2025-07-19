using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class TypesOrgan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organs_TypesOrgan_TypeOrganId",
                table: "Organs");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_TypesOrgan_BusinessId",
                table: "TypesOrgan");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TypesOrgan",
                table: "TypesOrgan");

            migrationBuilder.RenameTable(
                name: "TypesOrgan",
                newName: "TypesOrgans");

            migrationBuilder.RenameIndex(
                name: "IX_TypesOrgan_Description",
                table: "TypesOrgans",
                newName: "IX_TypesOrgans_Description");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_TypesOrgans_BusinessId",
                table: "TypesOrgans",
                column: "BusinessId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TypesOrgans",
                table: "TypesOrgans",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Organs_TypesOrgans_TypeOrganId",
                table: "Organs",
                column: "TypeOrganId",
                principalTable: "TypesOrgans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organs_TypesOrgans_TypeOrganId",
                table: "Organs");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_TypesOrgans_BusinessId",
                table: "TypesOrgans");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TypesOrgans",
                table: "TypesOrgans");

            migrationBuilder.RenameTable(
                name: "TypesOrgans",
                newName: "TypesOrgan");

            migrationBuilder.RenameIndex(
                name: "IX_TypesOrgans_Description",
                table: "TypesOrgan",
                newName: "IX_TypesOrgan_Description");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_TypesOrgan_BusinessId",
                table: "TypesOrgan",
                column: "BusinessId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TypesOrgan",
                table: "TypesOrgan",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Organs_TypesOrgan_TypeOrganId",
                table: "Organs",
                column: "TypeOrganId",
                principalTable: "TypesOrgan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
