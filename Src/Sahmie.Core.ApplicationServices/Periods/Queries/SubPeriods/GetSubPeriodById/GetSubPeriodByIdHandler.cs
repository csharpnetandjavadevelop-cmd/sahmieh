using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.SubPeriods.GetSubPeriodById;

public class GetSubPeriodByIdHandler : QueryHandler<GetSubPeriodByIdQuery, GetSubPeriodByIdResponse>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetSubPeriodByIdHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetSubPeriodByIdResponse>> Handle(GetSubPeriodByIdQuery request)
    {
        var controller = await _queryRepository.GetSubPeriodByIdAsync(request.Id);
        if (controller is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(controller, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(controller);
    }
}
