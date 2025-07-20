using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsByOrganIdDropDown;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.Sarfasls.GetSarfaslsByOrganIdDropDown;

public class GetSarfaslsByOrganIdDropDownHandler : QueryHandler<GetSarfaslsByOrganIdDropDownQuery, List<GetSarfaslsByOrganIdDropDownResponse>>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetSarfaslsByOrganIdDropDownHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<GetSarfaslsByOrganIdDropDownResponse>>> Handle(GetSarfaslsByOrganIdDropDownQuery request)
    {
        var list = await _queryRepository.GetSarfaslsBySubPeriodIdAsync(request.SubPeriodId);

        return Result(list);
    }
}
