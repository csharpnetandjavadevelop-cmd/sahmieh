using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;

namespace Sahmie.Core.ApplicationServices.Organs.Queries.Organs.GetOrganById;

public class GetOrganByIdHandler : QueryHandler<GetOrganByIdQuery, GetOrganByIdResponse>
{
    private readonly IOrganQueryRepository _queryRepository;

    public GetOrganByIdHandler(MaadServices maadServices, IOrganQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetOrganByIdResponse>> Handle(GetOrganByIdQuery request)
    {
        var Action = await _queryRepository.GetOrganByIdAsync(request.Id);
        if (Action is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(Action, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(Action);
    }
}
