using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriods;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodsDropDown;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.Periods.GetPeriodsDropDown;

public class GetPeriodsDropDownHandler : QueryHandler<GetPeriodsDropDownQuery, List<GetPeriodsDropDownResponse>>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetPeriodsDropDownHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<GetPeriodsDropDownResponse>>> Handle(GetPeriodsDropDownQuery request)
    {
        var list = await _queryRepository.GetPeriodsDropDownAsync(request);

        return Result(list);
    }
}
