using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Organs.Queries.TypesOrgans.GetTypesOrgans;

public class GetTypesOrgansQuery : IQuery<List<GetTypesOrgansResponse>>
{
    public long? Id { get; set; }
    public string? Title { get; set; }
}
