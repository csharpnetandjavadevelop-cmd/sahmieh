using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponce.Organs.Queries.Organs.GetOrganByTitle;

public class GetOrganByTitleQuery(string title) : IQuery<GetOrganByTitleResponse>
{
    public string Title { get; set; } = title;
}
