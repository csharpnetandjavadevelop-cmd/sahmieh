using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Exceptions.Queries;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionById;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;

namespace Sahmie.Core.ApplicationServices.Exceptions.Queries.Exceptions.GetExceptionById;

public class GetExceptionByIdHandler : QueryHandler<GetExceptionByIdQuery, GetExceptionByIdResponse>
{
    private readonly IExceptionQueryRepository _queryRepository;

    public GetExceptionByIdHandler(MaadServices maadServices, IExceptionQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetExceptionByIdResponse>> Handle(GetExceptionByIdQuery request)
    {
        var Exception = await _queryRepository.GetExceptionByIdAsync(request.Id);
        if (Exception is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(Exception, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(Exception);
    }
}
