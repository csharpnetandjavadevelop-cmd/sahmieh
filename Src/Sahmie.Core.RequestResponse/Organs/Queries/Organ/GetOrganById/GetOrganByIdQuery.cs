using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponce.Organs.Queries.Organs.GetOrganById;

public class GetOrganByIdQuery(long id) : IQuery<GetOrganByIdResponse>
{
    public long Id { get; set; } = id;
}
