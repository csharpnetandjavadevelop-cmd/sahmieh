using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Infra.Data.MaadAttribute;
using Sahmie.Core.Domain.Common.Enums.Sex;
using Sahmie.Core.Domain.Periods.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Infra.Sql.Query.Exceptions.Entities
{
    public class Exception
    {
        //[LogicallyDeleted(retruninselect: false)]
        public long Id { get; set; }
        public Guid BusinessId { get; set; }
        public string NationalCode { get; set; }
        public DateTime BirthDate { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public Sex Sex { get; set; }
        [NotMapped]
        public string SexString
        {
            get
            {
                return Sex switch
                {
                    Sex.Man => "مرد",
                    Sex.Woman => "زن",
                    _ => ""
                };
            }
            set { }
        }
        public long LetterNo { get; set; }
        public string Description { get; set; }
        public PeriodType Type { get; set; }
        [NotMapped]
        public string TypeString
        {
            get
            {
                return Type switch
                {
                    PeriodType.Haj => "حج تمتع",
                    PeriodType.Umrah => "عمره مفرده",
                    _ => ""
                };
            }
            set { }
        }
        public long Year { get; set; }
        public bool IsDeleted { get; set; }
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
