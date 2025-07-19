using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfasls;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.Sarfasls.GetSarfasls;

public class GetSarfaslsHandler : QueryHandler<GetSarfaslsQuery, DataResult<List<GetSarfaslsResponse>>>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetSarfaslsHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<DataResult<List<GetSarfaslsResponse>>>> Handle(GetSarfaslsQuery request)
    {
        var list = await _queryRepository.GetSarfaslsAsync(request);

        return Result(list);
    }
}
