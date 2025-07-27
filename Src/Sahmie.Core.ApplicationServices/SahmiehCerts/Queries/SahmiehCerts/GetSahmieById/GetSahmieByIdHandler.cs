using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.SahmiehCerts.Entities;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;

public class GetSahmieByIdHandler : QueryHandler<GetSahmieByIdQuery, DomainBusinessResult<GetSahmieByIdResponse>>
{
    private readonly ISahmieQueryRepository _queryRepository;
    private readonly ITranslator _translator;

    public GetSahmieByIdHandler(MaadServices maadServices, ISahmieQueryRepository queryRepository, ITranslator translator)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
        _translator = translator;
    }

    public override async Task<QueryResult<DomainBusinessResult<GetSahmieByIdResponse>>> Handle(GetSahmieByIdQuery request)
    {
        DomainBusinessResult<GetSahmieByIdResponse> result = new();
        var sahmie = await _queryRepository.GetSahmieByIdAsync(request.Id);
        if (sahmie is null)
        {
            result.AddError(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_EXIST, TranslatorKeys.Sahmie]);
            return Result(result);
        }


        return Result(result);
    }
}
