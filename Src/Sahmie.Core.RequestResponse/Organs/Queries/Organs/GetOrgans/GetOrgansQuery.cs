using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;

public class GetOrgansQuery : PageQuery<DataResult<List<GetOrgansResponse>>>
{
    public string? Title { get; set; }
    public int? TypeOrgan { get; set; }
}
