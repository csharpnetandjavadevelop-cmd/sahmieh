using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsByPeriodId;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.SubPeriods.GetSubPeriodsByPeriodId;

public class GetSubPeriodsByPeriodIdHandler : QueryHandler<GetSubPeriodsByPeriodIdQuery, List<GetSubPeriodsByPeriodIdResponse>>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetSubPeriodsByPeriodIdHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<GetSubPeriodsByPeriodIdResponse>>> Handle(GetSubPeriodsByPeriodIdQuery request)
    {
        var service = await _queryRepository.GetSubPeriodsByPeriodIdAsync(request.PeriodId);
        if (service == null) { return Result(new List<GetSubPeriodsByPeriodIdResponse>(), Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound); }
        var list = await _queryRepository.GetSubPeriodsByPeriodIdAsync(request.PeriodId);

        return Result(list);
    }
}
