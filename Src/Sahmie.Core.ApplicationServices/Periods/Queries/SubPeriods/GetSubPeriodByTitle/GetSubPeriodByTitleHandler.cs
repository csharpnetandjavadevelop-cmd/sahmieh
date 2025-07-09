using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodByTitle;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.SubPeriods.GetSubPeriodByTitle;

public class GetSubPeriodByTitleHandler : QueryHandler<GetSubPeriodByTitleQuery, GetSubPeriodByTitleResponse>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetSubPeriodByTitleHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetSubPeriodByTitleResponse>> Handle(GetSubPeriodByTitleQuery request)
    {
        var controller = await _queryRepository.GetSubPeriodByTitleAsync(request.Title);
        if (controller is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(controller, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(controller);
    }
}
