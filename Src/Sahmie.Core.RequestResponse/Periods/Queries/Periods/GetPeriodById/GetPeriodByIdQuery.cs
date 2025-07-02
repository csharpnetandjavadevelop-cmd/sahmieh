using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponce.Periods.Queries.Periods.GetPeriodById;

public class GetPeriodByIdQuery(long id) : IQuery<GetPeriodByIdResponse>
{
    public long Id { get; set; } = id;
}
