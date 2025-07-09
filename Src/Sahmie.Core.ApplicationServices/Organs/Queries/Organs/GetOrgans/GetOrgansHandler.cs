using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrgans;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslsBySarfaslId;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;

namespace Sahmie.Core.ApplicationServices.Organs.Queries.Organs.GetOrgans;

public class GetOrgansHandler : QueryHandler<GetOrgansQuery, List<GetOrgansResponse>>
{
    private readonly IOrganQueryRepository _queryRepository;

    public GetOrgansHandler(MaadServices maadServices, IOrganQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<GetOrgansResponse>>> Handle(GetOrgansQuery request)
    {
        var list = await _queryRepository.GetOrgansAsync();

        return Result(list);
    }
}
