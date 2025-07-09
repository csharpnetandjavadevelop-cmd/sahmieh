using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslById;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.Sarfasls.GetSarfaslById;

public class GetSarfaslByIdHandler : QueryHandler<GetSarfaslByIdQuery, GetSarfaslByIdResponse>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetSarfaslByIdHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetSarfaslByIdResponse>> Handle(GetSarfaslByIdQuery request)
    {
        var Action = await _queryRepository.GetSarfaslByIdAsync(request.Id);
        if (Action is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(Action, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(Action);
    }
}
