using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriods;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.Periods.GetPeriods;

public class GetPeriodsHandler : QueryHandler<GetPeriodsQuery, DataResult<List<GetPeriodsResponse>>>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetPeriodsHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<DataResult<List<GetPeriodsResponse>>>> Handle(GetPeriodsQuery request)
    {
        var list = await _queryRepository.GetPeriodsAsync(request);

        return Result(list);
    }
}
