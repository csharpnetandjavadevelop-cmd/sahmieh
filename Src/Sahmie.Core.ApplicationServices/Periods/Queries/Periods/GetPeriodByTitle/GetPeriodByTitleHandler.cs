using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodByTitle;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.Periods.GetPeriodByTitle;

public class GetPeriodByTitleHandler : QueryHandler<GetPeriodByTitleQuery,GetPeriodByTitleResponse>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetPeriodByTitleHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetPeriodByTitleResponse>> Handle(GetPeriodByTitleQuery request)
    {
        var service = await _queryRepository.GetPeriodByTitleAsync(request.Title);
        if (service is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(service, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(service);
    }
}
