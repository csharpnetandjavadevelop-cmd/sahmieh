using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;

public class GetSahmieByIdHandler : QueryHandler<GetSahmieByIdQuery, GetSahmieByIdResponse>
{
    private readonly ISahmieQueryRepository _queryRepository;

    public GetSahmieByIdHandler(MaadServices maadServices, ISahmieQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetSahmieByIdResponse>> Handle(GetSahmieByIdQuery request)
    {
        var Action = await _queryRepository.GetSahmieByIdAsync(request.Id);
        if (Action is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(Action, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(Action);
    }
}
