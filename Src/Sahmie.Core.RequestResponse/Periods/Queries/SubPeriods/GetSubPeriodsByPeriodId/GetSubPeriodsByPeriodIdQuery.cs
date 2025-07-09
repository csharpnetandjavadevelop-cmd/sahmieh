using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsByPeriodId;
public class GetSubPeriodsByPeriodIdQuery(long id) : IQuery<List<GetSubPeriodsByPeriodIdResponse>>
{
    public long PeriodId { get; set; } = id;
}
