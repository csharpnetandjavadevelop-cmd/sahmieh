using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;

public class GetOrganSarfaslByIdResponse
{
    public required long OrganId { get; set; }
    public required long ProvinceId { get; set; }
    public required int SahmiehCount { get; set; }
    public required long ManagerUserId { get; set; }
    public required long SarfaslId { get; set; }
    public required string ProvinceTitle { get; set; }
    public required string OrganTitle { get; set; }
}
