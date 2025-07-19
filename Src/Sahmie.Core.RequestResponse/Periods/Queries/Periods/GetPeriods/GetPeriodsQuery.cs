using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriods;
public class GetPeriodsQuery : PageQuery<DataResult<List<GetPeriodsResponse>>>
{
    public string? Title { get; set; }
    public int? Type { get; set; }
}
