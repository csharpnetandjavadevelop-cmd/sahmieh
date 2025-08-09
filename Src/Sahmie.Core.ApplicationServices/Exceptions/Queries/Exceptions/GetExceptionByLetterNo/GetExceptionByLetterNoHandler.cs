using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.Contract.Exceptions.Queries;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionByLetterNo;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionsByLetterNo;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;

namespace Sahmie.Core.ApplicationServices.Exceptions.Queries.Exceptions.GetExceptionByLetterNo;

public class GetExceptionByLetterNoHandler : QueryHandler<GetExceptionByLetterNoQuery, GetExceptionByLetterNoResponse>
{
    private readonly IExceptionQueryRepository _queryRepository;

    public GetExceptionByLetterNoHandler(MaadServices maadServices, IExceptionQueryRepository queryRepository)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<GetExceptionByLetterNoResponse>> Handle(GetExceptionByLetterNoQuery request)
    {
        var Exception = await _queryRepository.GetExceptionByLetterNoAsync(request.LetterNo);
        if (Exception is null)
            // TODO: Check why the NotFound Status code doesn't work with QueryResult
            return Result(Exception, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);

        return Result(Exception);
    }
}
