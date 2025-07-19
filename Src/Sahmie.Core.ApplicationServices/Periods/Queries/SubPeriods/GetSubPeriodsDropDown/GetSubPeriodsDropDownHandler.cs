using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsByPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsDropDown;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.SubPeriods.GetSubPeriodsDropDown;

public class GetSubPeriodsDropDownHandler : QueryHandler<GetSubPeriodsDropDownQuery, List<GetSubPeriodsDropDownResponse>>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetSubPeriodsDropDownHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<GetSubPeriodsDropDownResponse>>> Handle(GetSubPeriodsDropDownQuery request)
    {
        var subPeriods = await _queryRepository.GetSubPeriodsDropDownAsync(request);
        
        return Result(subPeriods);
    }
}
