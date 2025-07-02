using Maad.Core.Domain.ValueObjects;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph.Model;

namespace Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph
{
    public class GetPeriodGraphInputModel
    {
        public long? Id { get; set; }
        public BusinessId? BusinessId { get; set; }
        public string? Title { get; set; }
        public IncludeSubPeriodsModel? IncludeSubPeriodsModel { get; set; }
    }
}
