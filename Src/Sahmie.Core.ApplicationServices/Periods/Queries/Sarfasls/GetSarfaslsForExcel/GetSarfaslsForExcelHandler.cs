using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfasls;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsForExcel;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.Sarfasls.GetSarfaslsForExcel;

public class GetSarfaslsForExcelHandler : QueryHandler<GetSarfaslsForExcelQuery, DataResult<List<GetSarfaslsForExcelResponse>>>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetSarfaslsForExcelHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<DataResult<List<GetSarfaslsForExcelResponse>>>> Handle(GetSarfaslsForExcelQuery request)
    {
        var list = await _queryRepository.GetSarfaslsForExcelAsync(request);

        return Result(list);
    }
}
