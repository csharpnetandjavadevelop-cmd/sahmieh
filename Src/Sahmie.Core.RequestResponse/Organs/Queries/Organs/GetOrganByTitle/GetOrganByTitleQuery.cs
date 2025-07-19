using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganByTitle;

public class GetOrganByTitleQuery : IQuery<GetOrganByTitleResponse>
{
    public string Title { get; set; }
}
