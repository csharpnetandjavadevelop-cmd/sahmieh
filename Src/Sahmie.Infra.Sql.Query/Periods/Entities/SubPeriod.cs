
using Maad.Infra.Data.MaadAttribute;

namespace Sahmie.Infra.Sql.Query.Periods.Entities
{
    //[LogicallyDeleted(retruninselect: false)]
    public class SubPeriod
    {
        public long Id { get; set; }
        public Guid BusinessId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long PeriodId { get; set; }
        private readonly List<Sarfasl> _sarfasls = new();
        public bool IsDeleted { get; set; }
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
