using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrganByTitle;

public class GetOrganByTitleQuery : IQuery<GetOrganByTitleResponse>
{
    public string Title { get; set; }
}
