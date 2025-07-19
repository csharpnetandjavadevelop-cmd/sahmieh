using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgansDropDown;

namespace Sahmie.Core.ApplicationServices.Organs.Queries.Organs.GetOrgansDropDown;

public class GetOrgansDropDownHandler : QueryHandler<GetOrgansDropDownQuery, List<GetOrgansDropDownResponse>>
{
    private readonly IOrganQueryRepository _queryRepository;

    public GetOrgansDropDownHandler(MaadServices maadServices, IOrganQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<GetOrgansDropDownResponse>>> Handle(GetOrgansDropDownQuery request)
    {
        var list = await _queryRepository.GetOrgansValueLabelAsync(request);

        return Result(list);
    }
}
