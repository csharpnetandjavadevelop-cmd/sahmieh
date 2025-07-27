using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class Add_Seed_Organs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                
                if not exists (select * from TypesOrgans where title='HajoZiarat')
                insert into TypesOrgans values('HajoZiarat', N'حج و زیارت', null, null, null, 0, null, null, null, null, null, null, newid())
                
                if not exists (select * from TypesOrgans where title='BonyadShahid')
                insert into TypesOrgans values('BonyadShahid', N'بنیاد شهید', null, null, null, 0, null, null, null, null, null, null, newid())
                
                if not exists (select * from TypesOrgans where title='SetadeDaneshjuyi')
                insert into TypesOrgans values('SetadeDaneshjuyi', N'ستاد دانشجویی', null, null, null, 0, null, null, null, null, null, null, newid())
                
                if not exists (select * from TypesOrgans where title='SetadeDaneshamouzi')
                insert into TypesOrgans values('SetadeDaneshamouzi', N'ستاد دانش آموزی', null, null, null, 0, null, null, null, null, null, null, newid())


                insert into Organs values( N'حج و زیارت اردبيل', 'HajArdabil', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null, null, null, 0, null, null, null, null, null, null, newid(), 10,0)
                insert into Organs values( N'حج و زیارت آذربايجان شرقي', 'HajAzSharghi', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),11,0)
                insert into Organs values( N'حج و زیارت آذربايجان غربي', 'HajAzGharbi', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),12,0)
                insert into Organs values( N'حج و زیارت اصفهان', 'HajIsfahan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),13,0)
                insert into Organs values( N'حج و زیارت ايلام', 'HajIlam', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),14,0)
                insert into Organs values( N'حج و زیارت كرمانشاه', 'HajKermanshah', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),15,0)
                insert into Organs values( N'حج و زیارت بوشهر', 'HajBushehr', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),16,0)
                insert into Organs values( N'حج و زیارت تهران', 'HajTehran', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),17,0)
                insert into Organs values( N'حج و زیارت چهار محال و بختياري', 'HajBakhtiari', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),18,0)
                insert into Organs values( N'حج و زیارت خراسان رضوي', 'HajKhRazavi', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),19,0)
                insert into Organs values( N'حج و زیارت خوزستان', 'HajKhouzestan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),20,0)
                insert into Organs values( N'حج و زیارت زنجان', 'HajZanjan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),21,0)
                insert into Organs values( N'حج و زیارت سمنان', 'HajSemnan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),22,0)
                insert into Organs values( N'حج و زیارت سيستان و بلوچستان', 'HajSistanBaluchestan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),23,0)
                insert into Organs values( N'حج و زیارت فارس', 'HajFars', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),24,0)
                insert into Organs values( N'حج و زیارت كردستان', 'HajKordestan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),25,0)
                insert into Organs values( N'حج و زیارت كرمان', 'HajKerman', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),26,0)
                insert into Organs values( N'حج و زیارت كهكيلويه و بوير احمد', 'HajKohgiluye', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),27,0)
                insert into Organs values( N'حج و زیارت گيلان', 'HajGilan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),28,0)
                insert into Organs values( N'حج و زیارت لرستان', 'HajLorestan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),29,0)
                insert into Organs values( N'حج و زیارت مازندران', 'HajMazandaran', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),30,0)
                insert into Organs values( N'حج و زیارت مركزي', 'HajMarkazi', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),31,0)
                insert into Organs values( N'حج و زیارت هرمزگان', 'HajHormozgan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),32,0)
                insert into Organs values( N'حج و زیارت همدان', 'HajHamedan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),33,0)
                insert into Organs values( N'حج و زیارت يزد', 'HajYazd', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),34,0)
                insert into Organs values( N'حج و زیارت قم', 'HajGhom', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),35,0)
                insert into Organs values( N'حج و زیارت كاشان', 'HajKashan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),36,0)
                insert into Organs values( N'حج و زیارت قزوين', 'HajGhazvin', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),37,0)
                insert into Organs values( N'حج و زیارت گلستان', 'HajGolestan', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),38,0)
                insert into Organs values( N'حج و زیارت خراسان جنوبي', 'HajKhJunubi', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),39,0)
                insert into Organs values( N'حج و زیارت خراسان شمالي', 'HajKhShomali', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),40,0)
                insert into Organs values( N'حج و زیارت البرز', 'HajAlborz', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),41,0)



                insert into Organs values( N'بنیاد شهید', 'BonyadShahid', (select Id from TypesOrgans where title = 'BonyadShahid'),0,null,null,null,0,null,null,null,null,null,null,newid(),0,0)
                insert into Organs values( N'ستاد دانشجویی', 'SetadeDaneshjuyi', (select Id from TypesOrgans where title = 'SetadeDaneshjuyi'),0,null,null,null,0,null,null,null,null,null,null,newid(),0,0)
                insert into Organs values( N'ستاد دانش آموزی', 'SetadeDaneshamouzi', (select Id from TypesOrgans where title = 'SetadeDaneshamouzi'),0,null,null,null,0,null,null,null,null,null,null,newid(),0,0)
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    delete TypesOrgans where title = 'HajoZiarat'
                    delete TypesOrgans where title = 'BonyadShahid'
                    delete TypesOrgans where title = 'SetadeDaneshjuyi'
                    delete TypesOrgans where title = 'SetadeDaneshamouzi'
                                              
                    delete from organs where description = 'HajAzSharghi'
                    delete from organs where description = 'HajAzGharbi'
                    delete from organs where description = 'HajIsfahan'
                    delete from organs where description = 'HajIlam' 
                    delete from organs where description = 'HajKermanshah'
                    delete from organs where description = 'HajBushehr'
                    delete from organs where description = 'HajTehran'
                    delete from organs where description = 'HajBakhtiari'
                    delete from organs where description = 'HajKhRazavi'
                    delete from organs where description = 'HajKhouzesta'
                    delete from organs where description = 'HajZanjan'
                    delete from organs where description = 'HajSemnan'
                    delete from organs where description = 'HajSistanBaluchestan'
                    delete from organs where description = 'HajFars'
                    delete from organs where description = 'HajKordestan'
                    delete from organs where description = 'HajKerman'
                    delete from organs where description = 'HajKohgiluye'
                    delete from organs where description = 'HajGilan' 
                    delete from organs where description = 'HajLorestan'
                    delete from organs where description = 'HajMazandaran'
                    delete from organs where description = 'HajMarkazi'
                    delete from organs where description = 'HajHormozgan'
                    delete from organs where description = 'HajHamedan'
                    delete from organs where description = 'HajYazd' 
                    delete from organs where description = 'HajGhom' 
                    delete from organs where description = 'HajKashan' 
                    delete from organs where description = 'HajGhazvin' 
                    delete from organs where description = 'HajGolestan'
                    delete from organs where description = 'HajKhJunubi'
                    delete from organs where description = 'HajKhShomali'
                    delete from organs where description = 'HajAlborz'
                                               
                    delete from organs where description = 'BonyadShahid'
                    delete from organs where description = 'SetadeDaneshjuyi'
                    delete from organs where description = 'SetadeDaneshamouzi'

                ");
        }
    }
}
