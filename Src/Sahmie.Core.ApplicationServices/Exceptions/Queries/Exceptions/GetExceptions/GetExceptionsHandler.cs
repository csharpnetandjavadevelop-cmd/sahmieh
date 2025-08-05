using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Exceptions.Queries;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptions;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;

namespace Sahmie.Core.ApplicationServices.Exceptions.Queries.Exceptions.GetExceptions;

public class GetExceptionsHandler : QueryHandler<GetExceptionsQuery, DataResult<List<GetExceptionsResponse>>>
{
    private readonly IExceptionQueryRepository _queryRepository;

    public GetExceptionsHandler(MaadServices maadServices, IExceptionQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<DataResult<List<GetExceptionsResponse>>>> Handle(GetExceptionsQuery request)
    {
        var list = await _queryRepository.GetExceptionsAsync(request);

        return Result(list);
    }
}
