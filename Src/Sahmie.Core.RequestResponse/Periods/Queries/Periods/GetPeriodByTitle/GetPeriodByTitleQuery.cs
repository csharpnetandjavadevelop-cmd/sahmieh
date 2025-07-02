using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponce.Periods.Queries.Periods.GetPeriodByTitle;

public class GetPeriodByTitleQuery(string title) : IQuery<GetPeriodByTitleResponse>
{
    public string Title { get; set; } = title;
}
