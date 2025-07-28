using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;

public class GetOrganSarfaslByIdResponse
{
    public required long Id { get; set; }
    public required long OrganId { get; set; }
    public required long ProvinceId { get; set; }
    public required long PeriodId { get; set; }
    public required long SubPeriodId { get; set; }
    public required int SahmiehCount { get; set; }
    public required getOrganSarfaslUser ManagerUser { get; set; }
    public required long SarfaslId { get; set; }
    public required string ProvinceTitle { get; set; }
    public required string OrganTitle { get; set; }
}

public class getOrganSarfaslUser
{
    public long Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string NationalCode { get; set; }
    public string MobileNo { get; set; }
}
