using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslByTitle;

public class GetSarfaslByTitleQuery(string title) : IQuery<GetSarfaslByTitleResponse>
{
    public string Title { get; set; } = title;
}
