using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;

public class GetSahmiesQuery : PageQuery<DataResult<List<GetSahmiesResponse>>>
{
    public long? SarfaslId { get; set; }
    public string? NationalCode { get; set; }
}
