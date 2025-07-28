using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsByOrganIdDropDown;
public class GetSarfaslsByOrganIdDropDownQuery : IQuery<List<GetSarfaslsByOrganIdDropDownResponse>>
{
    public long OrganId { get; set; } 
    public long ProvinceId { get; set; } 
    public long UserId { get; set; }
    public string Role { get; set; }
}
