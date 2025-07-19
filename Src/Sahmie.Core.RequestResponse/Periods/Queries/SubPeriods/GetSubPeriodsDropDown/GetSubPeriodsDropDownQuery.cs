using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsDropDown;
public class GetSubPeriodsDropDownQuery : IQuery<List<GetSubPeriodsDropDownResponse>>
{
    public long PeriodId { get; set; }
}
