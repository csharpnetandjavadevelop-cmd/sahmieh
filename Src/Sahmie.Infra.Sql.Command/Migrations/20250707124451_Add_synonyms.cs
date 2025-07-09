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
            migrationBuilder.Sql(@"
        CREATE SYNONYM[dbo].[Countries] FOR[BasicInfo].[dbo].[Countries]
    ");
        
        migrationBuilder.Sql(@"
        CREATE SYNONYM [dbo].[Provinces] FOR [BasicInfo].[dbo].[provinces]
    ");
        
    migrationBuilder.Sql(@"
        CREATE SYNONYM [dbo].[Cities] FOR [BasicInfo].[dbo].cities
    ");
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
