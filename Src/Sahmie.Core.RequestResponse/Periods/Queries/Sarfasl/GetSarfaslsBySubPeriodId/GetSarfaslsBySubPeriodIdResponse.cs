using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;

public class GetSarfaslsBySubPeriodIdResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required long SubPeriodId { get; set; }
    public required long OrganId { get; set; }
    public required bool IsActive { get; set; }
    public required int SahmiehCount { get; set; }
    public required user ManagerUser { get; set; }
    public required TypeRegister TypeRegistry { get; set; }
    public required string TypeRegistryTitle { get; set; }
    public required int NotDispatchYears { get; set; }
    public required bool IsKarevanMandetory { get; set; }
    //public required long? KargroupId { get; set; }
}
public class user
{
    public long Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string NationalCode { get; set; }
    public string MobileNo { get; set; }
}
