using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodById;

public class GetPeriodByIdQuery : IQuery<GetPeriodByIdResponse>
{
    public long Id { get; set; } 
}
