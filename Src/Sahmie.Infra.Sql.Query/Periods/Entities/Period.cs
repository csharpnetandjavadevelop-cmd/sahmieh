using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Infra.Data.MaadAttribute;
using Sahmie.Core.Domain.Periods.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sahmie.Infra.Sql.Query.Periods.Entities
{
    //[LogicallyDeleted(retruninselect: false)]
    public class Period
    {
        public long Id { get; set; }
        public Guid BusinessId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Title { get; set; }
        public PeriodType Type { get; set; }
        public int Year { get; set; }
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
        private readonly List<SubPeriod> _subPeriods = new();
        public bool IsDeleted { get; set; }
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
