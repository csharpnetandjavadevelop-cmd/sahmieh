using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslsBySarfaslId;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.OrganSarfasls.GetOrganSarfaslsBySarfaslId;

public class GetOrganSarfaslsBySarfaslIdHandler : QueryHandler<GetOrganSarfaslsBySarfaslIdQuery, List<GetOrganSarfaslsBySarfaslIdResponse>>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetOrganSarfaslsBySarfaslIdHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<GetOrganSarfaslsBySarfaslIdResponse>>> Handle(GetOrganSarfaslsBySarfaslIdQuery request)
    {
        var list = await _queryRepository.GetOrganSarfaslsBySarfaslIdAsync(request.SarfaslId);

        return Result(list);
    }
}
