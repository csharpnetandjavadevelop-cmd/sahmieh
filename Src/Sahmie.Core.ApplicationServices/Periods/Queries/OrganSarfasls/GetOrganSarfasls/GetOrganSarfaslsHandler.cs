using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.OrganSarfasls.GetOrganSarfasls;

public class GetOrganSarfaslsHandler : QueryHandler<GetOrganSarfaslsQuery, DataResult<List<GetOrganSarfaslsResponse>>>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetOrganSarfaslsHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<DataResult<List<GetOrganSarfaslsResponse>>>> Handle(GetOrganSarfaslsQuery request)
    {
        var list = await _queryRepository.GetOrganSarfaslsAsync(request);

        return Result(list);
    }
}
