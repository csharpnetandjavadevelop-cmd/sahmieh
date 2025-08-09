using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsForExcel;
 
public class GetSarfaslsForExcelResponse
{ 
    public required long Id { get; set; } 
    public required string Title { get; set; } 
    //public required long OrganId { get; set; } 
    public required string PeriodTitle { get; set; }
    public required bool IsActive { get; set; }
    public required int SahmiehCount { get; set; }
    public int SumSahmiehCountDedicated { get; set; }
    public int SumSahmiehRegistered { get; set; }
    public int SumRegisteredInKarevan { get; set; }
    public required userForExcel ManagerUser { get; set; }
    //public required TypeRegister TypeRegistry { get; set; }
    public required string TypeRegistryTitle { get; set; }
    public required int NotDispatchYears { get; set; }
    //public required long? KargroupId { get; set; }
    public List<OrganSarfaslsForExcelResponse> OrganSarfasls { get; set; } = new();
    public required string SubPeriodTitle { get; set; }
    public required string OrganTitle { get; set; }
    public required bool IsFollowParent { get; set; }
    public required bool IsKarevanMandetory { get; set; }
}
public class OrganSarfaslsForExcelResponse
{ 
    public required string ProvinceTitle { get; set; }
    public required int SahmiehCount { get; set; }
    public required string ManagerUserName { get; set; }
    public required string SarfaslTitle { get; set; }
    public required string OrganTitle { get; set; }
}
public class userForExcel
{ 
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string NationalCode { get; set; }
    public string MobileNo { get; set; }
}
