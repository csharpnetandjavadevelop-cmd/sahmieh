using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;

namespace Sahmie.Core.ApplicationServices.Organs.Queries.Organs.GetOrgans;

public class GetOrgansHandler : QueryHandler<GetOrgansQuery, DataResult<List<GetOrgansResponse>>>
{
    private readonly IOrganQueryRepository _queryRepository;

    public GetOrgansHandler(MaadServices maadServices, IOrganQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<DataResult<List<GetOrgansResponse>>>> Handle(GetOrgansQuery request)
    {
        var list = await _queryRepository.GetOrgansAsync(request);

        return Result(list);
    }
}
