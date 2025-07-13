using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrganById;

public class GetOrganByIdQuery : IQuery<GetOrganByIdResponse>
{
    public long Id { get; set; }
}
