using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodByTitle;

public class GetSubPeriodByTitleQuery : IQuery<GetSubPeriodByTitleResponse>
{
    public string Title { get; set; } 
}
