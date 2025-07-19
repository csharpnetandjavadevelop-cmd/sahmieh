using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls;

public class GetOrganSarfaslsResponse
{
    public long OrganId { get; set; }
    public long ProvinceId { get; set; }
    public int SahmiehCount { get; set; }
    public long ManagerUserId { get; set; }
    public long SarfaslId { get; set; }
}
