using Maad.Core.ApplicationServices.Queries;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.ReportSahmies;
using System.Collections.Generic;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Queries.SahmiehCerts.ReportSahmies;

public class ReportSahmiesHandler : QueryHandler<ReportSahmiesQuery, DataResult<List<ReportSahmiesResponse>>>
{
    private readonly ISahmieQueryRepository _queryRepository;
    private readonly ITranslator translator;

    public ReportSahmiesHandler(MaadServices maadServices, ISahmieQueryRepository queryRepository, ITranslator translator)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
        this.translator = translator;
    }

    public override async Task<QueryResult<DataResult<List<ReportSahmiesResponse>>>> Handle(ReportSahmiesQuery request)
    {
        DataResult<List<ReportSahmiesResponse>> res = new();
        //if (request.NationalCode != null)
        //{
        //    try
        //    {
        //        NationalCode nc = NationalCode.FromString(request.NationalCode);
        //    }
        //    catch (Exception)
        //    {
        //        res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(NationalCode)]);
        //        return Result(res);
        //    }
        //}
        var list = await _queryRepository.ReportSahmiesAsync(request);
        res = list;

        return Result(res);
    }
}
