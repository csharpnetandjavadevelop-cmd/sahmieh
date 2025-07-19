using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.TypesOrgans.GetTypesOrgans;

namespace Sahmie.Core.ApplicationServices.Organs.Queries.TypesOrgans.GetTypesOrgans;

public class GetTypesOrgansHandler : QueryHandler<GetTypesOrgansQuery, List<GetTypesOrgansResponse>>
{
    private readonly IOrganQueryRepository _queryRepository;

    public GetTypesOrgansHandler(MaadServices maadServices, IOrganQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<GetTypesOrgansResponse>>> Handle(GetTypesOrgansQuery request)
    {
        var list = await _queryRepository.GetTypesOrgansAsync(request);

        return Result(list);
    }
}
