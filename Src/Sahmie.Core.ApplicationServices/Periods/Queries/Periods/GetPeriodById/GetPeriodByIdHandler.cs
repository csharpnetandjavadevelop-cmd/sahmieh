using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodById;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.Periods.GetPeriodById;

public class GetPeriodByIdHandler : QueryHandler<GetPeriodByIdQuery,GetPeriodByIdResponse>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetPeriodByIdHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetPeriodByIdResponse>> Handle(GetPeriodByIdQuery request)
    {
        var service = await _queryRepository.GetPeriodByIdAsync(request.Id);
        if (service is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(service, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(service);
    }
}
