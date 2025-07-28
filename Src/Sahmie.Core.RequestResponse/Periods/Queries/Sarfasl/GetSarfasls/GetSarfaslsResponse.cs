using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfasls;
 
public class GetSarfaslsResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required long SubPeriodId { get; set; }
    public required long OrganId { get; set; }
    public required long PeriodId { get; set; }
    public required string PeriodTitle { get; set; }
    public required bool IsActive { get; set; }
    public required int SahmiehCount { get; set; }
    public int SumSahmiehCountDedicated { get; set; }
    public int SumSahmiehRegistered { get; set; }
    public int SumRegisteredInKarevan { get; set; }
    public required user ManagerUser { get; set; }
    public required TypeRegister TypeRegistry { get; set; }
    public required string TypeRegistryTitle { get; set; }
    public required int NotDispatchYears { get; set; }
    //public required long? KargroupId { get; set; }
    public List<OrganSarfaslsResponse> OrganSarfasls { get; set; } = new();
    public required string SubPeriodTitle { get; set; }
    public required string OrganTitle { get; set; }
    public required bool IsFollowParent { get; set; }
    public required bool IsKarevanMandetory { get; set; }
}
public class OrganSarfaslsResponse
{
    public required long OrganId { get; set; }
    public required long ProvinceId { get; set; }
    public required int SahmiehCount { get; set; }
    public required long ManagerUserId { get; set; }
    public required long SarfaslId { get; set; }
    public required string OrganTitle { get; set; }
}
public class user
{
    public long Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string NationalCode { get; set; }
    public string MobileNo { get; set; }
}
