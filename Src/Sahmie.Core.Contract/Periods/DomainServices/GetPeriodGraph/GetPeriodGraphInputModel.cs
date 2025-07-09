using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Core.Domain.ValueObjects;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph.Model;
using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph
{
    public class GetPeriodGraphInputModel
    {
        public long? Id { get; set; }
        public BusinessId? BusinessId { get; set; }
        public string? Title { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; } 
        public int Type { get; set; }
        public IncludeSubPeriodsModel? IncludeSubPeriodsModel { get; set; }
    }
}
