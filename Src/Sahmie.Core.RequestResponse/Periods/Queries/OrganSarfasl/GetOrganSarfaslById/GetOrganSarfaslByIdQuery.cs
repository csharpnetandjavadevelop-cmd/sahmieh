using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;

public class GetOrganSarfaslByIdQuery(long id) : IQuery<GetOrganSarfaslByIdResponse>
{
    public long Id { get; set; } = id;
}
