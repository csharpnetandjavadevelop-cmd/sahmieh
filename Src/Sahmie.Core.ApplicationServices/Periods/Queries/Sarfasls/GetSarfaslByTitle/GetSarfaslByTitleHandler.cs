using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslByTitle;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.Sarfasls.GetSarfaslByTitle;

public class GetSarfaslByTitleHandler : QueryHandler<GetSarfaslByTitleQuery, GetSarfaslByTitleResponse>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetSarfaslByTitleHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetSarfaslByTitleResponse>> Handle(GetSarfaslByTitleQuery request)
    {
        var Action = await _queryRepository.GetSarfaslByTitleAsync(request.Title);
        if (Action is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(Action, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(Action);
    }
}
