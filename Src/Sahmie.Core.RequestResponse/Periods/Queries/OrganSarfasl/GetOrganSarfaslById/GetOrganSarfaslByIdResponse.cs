using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;

public class GetOrganSarfaslByIdResponse
{
    public long OrganId { get; set; }
    public long ProvinceId { get; set; }
    public int SahmiehCount { get; set; }
    public long ManagerUserId { get; set; }
    public long SarfaslId { get; set; }
}
