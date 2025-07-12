using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class edit_valueObjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "PK_TypesOrgan_Title",
                table: "TypesOrgan");

            migrationBuilder.DropIndex(
                name: "PK_SubPeriod_Title",
                table: "SubPeriods");

            migrationBuilder.DropIndex(
                name: "PK_Sarfasl_Title",
                table: "Sarfasls");

            migrationBuilder.DropIndex(
                name: "IX_Sahmies_NationalCode",
                table: "Sahmies");

            migrationBuilder.DropIndex(
                name: "PK_Period_Title",
                table: "Periods");

            migrationBuilder.DropIndex(
                name: "PK_Organ_Title",
                table: "Organs");

            migrationBuilder.RenameIndex(
                name: "PK_TypesOrgan_Description",
                table: "TypesOrgan",
                newName: "IX_TypesOrgan_Description");

            migrationBuilder.RenameIndex(
                name: "PK_Organ_Description",
                table: "Organs",
                newName: "IX_Organs_Description");

            migrationBuilder.AlterColumn<string>(
                name: "NationalCode",
                table: "Sahmies",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sahmies_NationalCode",
                table: "Sahmies",
                column: "NationalCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sahmies_NationalCode",
                table: "Sahmies");

            migrationBuilder.RenameIndex(
                name: "IX_TypesOrgan_Description",
                table: "TypesOrgan",
                newName: "PK_TypesOrgan_Description");

            migrationBuilder.RenameIndex(
                name: "IX_Organs_Description",
                table: "Organs",
                newName: "PK_Organ_Description");

            migrationBuilder.AlterColumn<string>(
                name: "NationalCode",
                table: "Sahmies",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.CreateIndex(
                name: "PK_TypesOrgan_Title",
                table: "TypesOrgan",
                columns: new[] { "Title", "Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "PK_SubPeriod_Title",
                table: "SubPeriods",
                columns: new[] { "Title", "Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "PK_Sarfasl_Title",
                table: "Sarfasls",
                columns: new[] { "Title", "Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sahmies_NationalCode",
                table: "Sahmies",
                column: "NationalCode",
                unique: true,
                filter: "[NationalCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "PK_Period_Title",
                table: "Periods",
                columns: new[] { "Title", "Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "PK_Organ_Title",
                table: "Organs",
                columns: new[] { "Title", "Id" },
                unique: true);
        }
    }
}
