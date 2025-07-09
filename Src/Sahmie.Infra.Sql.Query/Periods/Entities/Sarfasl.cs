

namespace Sahmie.Infra.Sql.Query.Periods.Entities
{
    public class Sarfasl
    {
        public long Id { get; set; }
        public Guid BusinessId { get; set; }
        public long SubPeriodId { get; set; }
        public string Title { get; set; }
        public long OrganId { get; set; }
        public bool IsActive { get; set; }
        public int SahmiehCount { get; set; }
        public long ManagerUserId { get; set; }
        public int TypeRegistry { get; set; }
        public int NotDispatchYears { get; set; }
        public long? KargroupId { get; set; }
        private readonly List<OrganSarfasl> _organSarfasls = new();
        public bool Deleted { get; set; }
        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
