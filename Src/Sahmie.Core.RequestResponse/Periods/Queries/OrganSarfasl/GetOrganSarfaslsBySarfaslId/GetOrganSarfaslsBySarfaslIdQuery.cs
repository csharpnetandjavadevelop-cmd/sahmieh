using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslsBySarfaslId;
public class GetOrganSarfaslsBySarfaslIdQuery(long id) : IQuery<List<GetOrganSarfaslsBySarfaslIdResponse>>
{
    public long SarfaslId { get; set; } = id;
}
