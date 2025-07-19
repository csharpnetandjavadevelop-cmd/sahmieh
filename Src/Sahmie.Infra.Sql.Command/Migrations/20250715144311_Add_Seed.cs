using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore.Migrations;
using System.Collections.Generic;

#nullable disable

namespace Sahmie.Infra.Sql.Command.Migrations
{
    /// <inheritdoc />
    public partial class Add_Seed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                
                insert into TypesOrgans values('HajoZiarat', N'حج و زیارت', null, null, null, 0, null, null, null, null, null, null, newid())
                insert into TypesOrgans values('BonyadShahid', N'بنیاد شهید', null, null, null, 0, null, null, null, null, null, null, newid())
                insert into TypesOrgans values('SetadeDaneshjuyi', N'ستاد دانشجویی', null, null, null, 0, null, null, null, null, null, null, newid())
                insert into TypesOrgans values('SetadeDaneshamouzi', N'ستاد دانش آموزی', null, null, null, 0, null, null, null, null, null, null, newid())


                insert into Organs values('HajArdabil', N'حج و زیارت اردبيل', (select Id from TypesOrgans where title = 'HajoZiarat'),0,null, null, null, 0, null, null, null, null, null, null, newid(), 10)
                insert into Organs values('HajAzSharghi',N'حج و زیارت آذربايجان شرقي',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),11)
                insert into Organs values('HajAzGharbi',N'حج و زیارت آذربايجان غربي',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),12)
                insert into Organs values('HajIsfahan',N'حج و زیارت اصفهان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),13)
                insert into Organs values('HajIlam',N'حج و زیارت ايلام',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),14)
                insert into Organs values('HajKermanshah',N'حج و زیارت كرمانشاه',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),15)
                insert into Organs values('HajBushehr',N'حج و زیارت بوشهر',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),16)
                insert into Organs values('HajTehran',N'حج و زیارت تهران',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),17)
                insert into Organs values('HajBakhtiari',N'حج و زیارت چهار محال و بختياري',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),18)
                insert into Organs values('HajKhRazavi',N'حج و زیارت خراسان رضوي',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),19)
                insert into Organs values('HajKhouzestan',N'حج و زیارت خوزستان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),20)
                insert into Organs values('HajZanjan',N'حج و زیارت زنجان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),21)
                insert into Organs values('HajSemnan',N'حج و زیارت سمنان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),22)
                insert into Organs values('HajSistanBaluchestan',N'حج و زیارت سيستان و بلوچستان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),23)
                insert into Organs values('HajFars',N'حج و زیارت فارس',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),24)
                insert into Organs values('HajKordestan',N'حج و زیارت كردستان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),25)
                insert into Organs values('HajKerman',N'حج و زیارت كرمان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),26)
                insert into Organs values('HajKohgiluye',N'حج و زیارت كهكيلويه و بوير احمد',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),27)
                insert into Organs values('HajGilan',N'حج و زیارت گيلان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),28)
                insert into Organs values('HajLorestan',N'حج و زیارت لرستان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),29)
                insert into Organs values('HajMazandaran',N'حج و زیارت مازندران',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),30)
                insert into Organs values('HajMarkazi',N'حج و زیارت مركزي',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),31)
                insert into Organs values('HajHormozgan',N'حج و زیارت هرمزگان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),32)
                insert into Organs values('HajHamedan',N'حج و زیارت همدان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),33)
                insert into Organs values('HajYazd',N'حج و زیارت يزد',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),34)
                insert into Organs values('HajGhom',N'حج و زیارت قم',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),35)
                insert into Organs values('HajKashan',N'حج و زیارت كاشان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),36)
                insert into Organs values('HajGhazvin',N'حج و زیارت قزوين',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),37)
                insert into Organs values('HajGolestan',N'حج و زیارت گلستان',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),38)
                insert into Organs values('HajKhJunubi',N'حج و زیارت خراسان جنوبي',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),39)
                insert into Organs values('HajKhShomali',N'حج و زیارت خراسان شمالي',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),40)
                insert into Organs values('HajAlborz',N'حج و زیارت البرز',(select Id from TypesOrgans where title = 'HajoZiarat'),0,null,null,null,0,null,null,null,null,null,null,newid(),41)



                insert into Organs values('BonyadShahid',N'بنیاد شهید',(select Id from TypesOrgans where title = 'BonyadShahid'),0,null,null,null,0,null,null,null,null,null,null,newid(),0)
                insert into Organs values('SetadeDaneshjuyi',N'ستاد دانشجویی',(select Id from TypesOrgans where title = 'SetadeDaneshjuyi'),0,null,null,null,0,null,null,null,null,null,null,newid(),0)
                insert into Organs values('SetadeDaneshamouzi',N'ستاد دانش آموزی',(select Id from TypesOrgans where title = 'SetadeDaneshamouzi'),0,null,null,null,0,null,null,null,null,null,null,newid(),0)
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

                    delete from organs where title='HajAzSharghi'
                    delete from organs where title='HajAzGharbi'
                    delete from organs where title='HajIsfahan'
                    delete from organs where title='HajIlam' 
                    delete from organs where title='HajKermanshah'
                    delete from organs where title='HajBushehr'
                    delete from organs where title='HajTehran'
                    delete from organs where title='HajBakhtiari'
                    delete from organs where title='HajKhRazavi'
                    delete from organs where title='HajKhouzesta'
                    delete from organs where title='HajZanjan'
                    delete from organs where title='HajSemnan'
                    delete from organs where title='HajSistanBaluchestan'
                    delete from organs where title='HajFars'
                    delete from organs where title='HajKordestan'
                    delete from organs where title='HajKerman'
                    delete from organs where title='HajKohgiluye'
                    delete from organs where title='HajGilan' 
                    delete from organs where title='HajLorestan'
                    delete from organs where title='HajMazandaran'
                    delete from organs where title='HajMarkazi'
                    delete from organs where title='HajHormozgan'
                    delete from organs where title='HajHamedan'
                    delete from organs where title='HajYazd' 
                    delete from organs where title='HajGhom' 
                    delete from organs where title='HajKashan' 
                    delete from organs where title='HajGhazvin' 
                    delete from organs where title='HajGolestan'
                    delete from organs where title='HajKhJunubi'
                    delete from organs where title='HajKhShomali'
                    delete from organs where title='HajAlborz'

                    delete from organs where title='BonyadShahid'
                    delete from organs where title='SetadeDaneshjuyi'
                    delete from organs where title='SetadeDaneshamouzi'

                ");
        }
    }
}
