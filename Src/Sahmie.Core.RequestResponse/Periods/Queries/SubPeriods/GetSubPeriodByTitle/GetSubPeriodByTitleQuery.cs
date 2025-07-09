using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodByTitle;

public class GetSubPeriodByTitleQuery(string title) : IQuery<GetSubPeriodByTitleResponse>
{
    public string Title { get; set; } = title;
}
