using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;

namespace Sahmie.Core.ApplicationServices.Users.Queries.Users.GetUsers;

public class GetUsersHandler : QueryHandler<GetUsersQuery, DataResult<List<GetUsersResponse>>>
{
    private readonly IUserQueryRepository _queryRepository;

    public GetUsersHandler(MaadServices maadServices, IUserQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<DataResult<List<GetUsersResponse>>>> Handle(GetUsersQuery request)
    {
        var list = await _queryRepository.GetUsersAsync(request);

        return Result(list);
    }
}
