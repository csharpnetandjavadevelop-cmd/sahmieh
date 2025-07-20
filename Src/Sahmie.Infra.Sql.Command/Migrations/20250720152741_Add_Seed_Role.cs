using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class Add_Seed_Role : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@" 
                if not exists (select 1 from roles where Title='Admin') insert into Roles values ('Admin',N'ادمین',null,null,null,0,null,null,null,null,null,null,newid())
                if not exists (select 1 from roles where Title='Organ') insert into Roles values ('Organ',N'ارگان',null,null,null,0,null,null,null,null,null,null,newid())
                if not exists (select 1 from roles where Title='Operator') insert into Roles values ('Operator',N'اپراتور',null,null,null,0,null,null,null,null,null,null,newid())
             ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@" 
                delete roles where Title='Admin'
                delete roles where Title='Organ'
                delete roles where Title='Operator'
             ");
        }
    }
}
