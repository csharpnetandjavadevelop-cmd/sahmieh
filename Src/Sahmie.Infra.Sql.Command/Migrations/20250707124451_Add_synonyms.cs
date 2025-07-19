using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.Migrations;
using static Pipelines.Sockets.Unofficial.SocketConnection;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class Add_synonyms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql("IF EXISTS(SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Cities') DROP TABLE Cities;");
            migrationBuilder.Sql("IF EXISTS(SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Provinces') Drop Table Provinces");
            migrationBuilder.Sql("IF EXISTS(SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Countries') Drop Table Countries");
            // Create the synonym
            migrationBuilder.Sql("IF OBJECT_ID('Countries', 'SN') IS NULL CREATE SYNONYM [dbo].[Countries] FOR [BasicInfo].[dbo].[Countries];");
            // Create the synonym
            migrationBuilder.Sql("IF OBJECT_ID('Provinces', 'SN') IS NULL CREATE SYNONYM [dbo].[Provinces] FOR [BasicInfo].[dbo].[Provinces];");
            // Create the synonym
            migrationBuilder.Sql("IF OBJECT_ID('Cities', 'SN') IS NULL CREATE SYNONYM [dbo].[Cities] FOR [BasicInfo].[dbo].[Cities];");
        }

/// <inheritdoc />
protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        DROP SYNONYM [dbo].[Countries];
    ");
            migrationBuilder.Sql(@"
        DROP SYNONYM [dbo].[provinces];
    ");
            migrationBuilder.Sql(@"
        DROP SYNONYM [dbo].[Cities];
    ");
        }
    }
}
