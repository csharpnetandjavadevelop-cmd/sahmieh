using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;

namespace Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;

public class GetOrganByIdQuery : IQuery<GetOrganByIdResponse>
{
    public long Id { get; set; }
}
