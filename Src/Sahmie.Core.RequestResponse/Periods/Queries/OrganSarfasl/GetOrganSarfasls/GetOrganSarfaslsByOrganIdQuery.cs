using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls;
public class GetOrganSarfaslsByOrganIdQuery : PageQuery<DataResult<List<GetOrganSarfaslsResponse>>>
{
    //public long OrganId { get; set; }
    public long? SarfaslId { get; set; }
    public long? ProvinceId { get; set; }
}
