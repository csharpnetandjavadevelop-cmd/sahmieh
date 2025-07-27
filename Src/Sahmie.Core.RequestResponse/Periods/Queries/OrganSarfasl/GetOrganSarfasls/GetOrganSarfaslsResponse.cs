using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls;

public class GetOrganSarfaslsResponse
{
    public required long Id { get; set; }
    public required long OrganId { get; set; }
    public required string OrganTitle { get; set; }
    public required long ProvinceId { get; set; }
    public required string ProvinceTitle { get; set; }
    public required int SahmiehCount { get; set; }
    public required long ManagerUserId { get; set; }
    public required long SarfaslId { get; set; }
    public required string SarfaslTitle { get; set; }
    public int SumSahmiehRegistered { get; set; }
    public int SumRegisteredInKarevan { get; set; }
}
