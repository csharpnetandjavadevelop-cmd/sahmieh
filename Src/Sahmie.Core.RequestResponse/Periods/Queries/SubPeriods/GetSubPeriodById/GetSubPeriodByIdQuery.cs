using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;

public class GetSubPeriodByIdQuery : IQuery<GetSubPeriodByIdResponse>
{
    public long Id { get; set; }
}
