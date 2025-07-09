using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;

namespace Sahmie.Core.ApplicationServices.Periods.Queries.OrganSarfasls.GetOrganSarfaslById;

public class GetOrganSarfaslByIdHandler : QueryHandler<GetOrganSarfaslByIdQuery, GetOrganSarfaslByIdResponse>
{
    private readonly IPeriodQueryRepository _queryRepository;

    public GetOrganSarfaslByIdHandler(MaadServices maadServices, IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetOrganSarfaslByIdResponse>> Handle(GetOrganSarfaslByIdQuery request)
    {
        var Action = await _queryRepository.GetOrganSarfaslByIdAsync(request.Id);
        if (Action is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(Action, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(Action);
    }
}
