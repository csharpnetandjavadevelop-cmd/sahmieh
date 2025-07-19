using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgansDropDown;

public class GetOrgansDropDownQuery : PageQuery<List<GetOrgansDropDownResponse>>
{
    public string? Title { get; set; }
    public int? TypeOrgan { get; set; }
}
