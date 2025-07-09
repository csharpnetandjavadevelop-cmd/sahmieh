using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.Sarfasls.GetSarfaslsBySubPeriodId;

public class GetSarfaslsBySubPeriodIdHandler : QueryHandler<GetSarfaslsBySubPeriodIdQuery, List<GetSarfaslsBySubPeriodIdResponse>>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetSarfaslsBySubPeriodIdHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<GetSarfaslsBySubPeriodIdResponse>>> Handle(GetSarfaslsBySubPeriodIdQuery request)
    {
        var list = await _queryRepository.GetSarfaslsBySubPeriodIdAsync(request.SubPeriodId);

        return Result(list);
    }
}
