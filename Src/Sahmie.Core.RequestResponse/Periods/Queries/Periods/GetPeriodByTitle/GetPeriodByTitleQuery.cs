using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodByTitle;

public class GetPeriodByTitleQuery : IQuery<GetPeriodByTitleResponse>
{
    public string Title { get; set; } 
}
