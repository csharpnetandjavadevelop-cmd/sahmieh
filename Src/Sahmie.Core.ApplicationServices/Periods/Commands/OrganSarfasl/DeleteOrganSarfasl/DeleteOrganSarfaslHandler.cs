using Serilog;
using Maad.Utilities;
using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.DeleteSubPeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.DeleteOrganSarfasl;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Contract.Periods.Queries;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.OrganSarfasl.DeleteOrganSarfasl;

public class DeleteOrganSarfaslHandler : CommandHandler<DeleteOrganSarfaslCommand>
{
    #region DI & Ctor
    private static readonly ILogger _logger = Log.ForContext(typeof(DeleteOrganSarfaslHandler));
    private readonly IPeriodCommandRepository _commandRepository;
    private readonly IPeriodQueryRepository _queryRepository;
    private readonly ISahmieQueryRepository _sahmieQueryRepository;
    private readonly IGetPeriodGraph _getSericeGraph;
    private readonly ITranslator translator;

    public DeleteOrganSarfaslHandler(MaadServices maadServices,
                                     IGetPeriodGraph getServiceGraph,
                                     IPeriodCommandRepository commandRepository,
                                     ITranslator translator,
                                     ISahmieQueryRepository sahmieQueryRepository,
                                     IPeriodQueryRepository queryRepository)
        : base(maadServices)
    {
        _getSericeGraph = getServiceGraph;
        _commandRepository = commandRepository;
        this.translator = translator;
        _sahmieQueryRepository = sahmieQueryRepository;
        _queryRepository = queryRepository;
    }

    public override bool Equals(object? obj)
    {
        return obj is DeleteOrganSarfaslHandler handler &&
               EqualityComparer<IGetPeriodGraph>.Default.Equals(_getSericeGraph, handler._getSericeGraph);
    }
    #endregion

    #region Handle
    public override async Task<CommandResult> Handle(DeleteOrganSarfaslCommand request)
    {
        _logger.Information("DeleteOrganSarfaslCommand :   {@request}  ", request);

        var organSarfasl = _queryRepository.GetOrganSarfaslByIdAsync(request.Id).Result;

        #region Get OrganSarfasl Graph
        GetPeriodGraphInputModel getPeriodGraphModle = new()
        {
            Id = organSarfasl.PeriodId,
            IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel()
            {
                Id = organSarfasl.SubPeriodId,
                IncludeSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSarfaslModel()
                { Id = request.SarfaslId, IncludeOrganSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeOrganSarfaslModel() { Id = request.Id } }
            }
        };
        var periodResult = await _getSericeGraph.GetGraph(model: getPeriodGraphModle);
        if (!periodResult.IsSuccess)
        {
            foreach (var error in periodResult.Errors)
            {
                AddMessage(error.Message, error.Parameters);
            }
            return Result(ApplicationServiceStatus.ValidationError);
        }
        var period = periodResult.Result;
        if (period == null)
        {
            AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Period]);
            return Result(ApplicationServiceStatus.ValidationError);
        }
        var subPeriod = period.SubPeriods.Where(c => c.Id == organSarfasl.SubPeriodId).SingleOrDefault();
        if (subPeriod == null)
        {
            AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod]);
            return Result(ApplicationServiceStatus.ValidationError);
        }
        var sarfasl = subPeriod.Sarfasls.Where(sarfasl => sarfasl.Id == request.SarfaslId).SingleOrDefault();
        if (sarfasl == null)
        {
            AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sarfasl]);
            return Result(ApplicationServiceStatus.ValidationError);
        }
        var organSarfasl_ = sarfasl.OrganSarfasls.Where(organSarfasl => organSarfasl.Id == request.Id).SingleOrDefault();
        if (organSarfasl_ == null)
        {
            AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganSarfasl]);
            return Result(ApplicationServiceStatus.ValidationError);
        }

        var sahmies = _sahmieQueryRepository.GetSahmiesAsync(new RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies.GetSahmiesQuery() { SarfaslId = organSarfasl_.Id }).Result;
        if (sahmies.Data.Count() > 0)
        {
            AddMessage(TranslatorKeys.VALIDATION_ERROR_OrganSarfaslHasSahmie);
            return Result(ApplicationServiceStatus.ValidationError);
        }
        organSarfasl_.Delete();
        #endregion
        _logger.Information("DeleteOrganSarfaslCommand :   {@response}  ", period);

        #region Commit
        await _commandRepository.CommitAsync();
        #endregion

        return Ok();
    }
    #endregion
}
