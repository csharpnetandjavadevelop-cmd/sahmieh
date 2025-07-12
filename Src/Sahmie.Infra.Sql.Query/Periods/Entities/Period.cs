using Maad.Core.Domain.Toolkits.ValueObjects;

namespace Sahmie.Infra.Sql.Query.Periods.Entities
{
    public class Period
    {
        public long Id { get; set; }
        public Guid BusinessId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Title { get; set; }
        public int Type { get; set; }
        private readonly List<SubPeriod> _subPeriods = new();
        public bool Deleted { get; set; }
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
