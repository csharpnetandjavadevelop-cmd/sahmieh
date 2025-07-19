using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;

public class GetSahmiesHandler : QueryHandler<GetSahmiesQuery, DataResult<List<GetSahmiesResponse>>>
{
    private readonly ISahmieQueryRepository _queryRepository;

    public GetSahmiesHandler(MaadServices maadServices, ISahmieQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<DataResult<List<GetSahmiesResponse>>>> Handle(GetSahmiesQuery request)
    {
        var list = await _queryRepository.GetSahmiesAsync(request);

        return Result(list);
    }
}
