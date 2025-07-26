using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;

public class GetSahmiesQuery : PageQuery<DataResult<List<GetSahmiesResponse>>>
{
    public long? OrganSarfaslId { get; set; }
}
