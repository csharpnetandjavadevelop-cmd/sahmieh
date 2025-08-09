using Serilog;
using Maad.Utilities;
using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.DeleteSubPeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.DeleteSarfasl;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Queries;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Sarfasl.DeleteSarfasl;

public class DeleteSarfaslHandler : CommandHandler<DeleteSarfaslCommand>
{
    #region DI & Ctor
    private static readonly ILogger _logger = Log.ForContext(typeof(DeleteSarfaslHandler));
    private readonly ISahmieQueryRepository _sahmieQueryRepository;
    private readonly IPeriodCommandRepository _commandRepository;
    private readonly IOrganQueryRepository _organQueryRepository;
    private readonly IGetPeriodGraph _getSericeGraph;
    private readonly ITranslator translator;

    public DeleteSarfaslHandler(MaadServices maadServices,
                                     IGetPeriodGraph getServiceGraph,
                                     IPeriodCommandRepository commandRepository,
                                     ITranslator translator,
                                     IOrganQueryRepository organQueryRepository,
                                     ISahmieQueryRepository sahmieQueryRepository)
        : base(maadServices)
    {
        _getSericeGraph = getServiceGraph;
        _commandRepository = commandRepository;
        this.translator = translator;
        _organQueryRepository = organQueryRepository;
        _sahmieQueryRepository = sahmieQueryRepository;
    }

    public override bool Equals(object? obj)
    {
        return obj is DeleteSarfaslHandler handler &&
               EqualityComparer<IGetPeriodGraph>.Default.Equals(_getSericeGraph, handler._getSericeGraph);
    }
    #endregion

    #region Handle
    public override async Task<CommandResult> Handle(DeleteSarfaslCommand request)
    {
        _logger.Information("DeleteSarfaslCommand :   {@request}  ", request);

        #region Get Period Graph
        GetPeriodGraphInputModel getSubPeriodGraphModle = new()
        {
            Id = request.PeriodId,
            IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel()
            {
                Id = request.SubPeriodId,
                IncludeSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSarfaslModel()
                {
                    Id = request.Id,
                    IncludeOrganSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeOrganSarfaslModel()
                    { NeedAll = true }
                }
            }
        };
        var periodResult = await _getSericeGraph.GetGraph(model: getSubPeriodGraphModle);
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
        var subPeriod = period.SubPeriods.Where(c => c.Id == request.SubPeriodId).SingleOrDefault();
        if (subPeriod == null)
        {
            AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod]);
            return Result(ApplicationServiceStatus.ValidationError);
        }
        var sarfasl = subPeriod.Sarfasls.Where(sarfasl => sarfasl.Id == request.Id).SingleOrDefault();
        if (sarfasl == null)
        {
            AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sarfasl]);
            return Result(ApplicationServiceStatus.ValidationError);
        }

        var organ = _organQueryRepository.GetOrganByIdAsync(sarfasl.OrganId).Result;

        bool organIsHajoZiarat = organ.TypeOrganEngTitle == "HajoZiarat";

        if (organIsHajoZiarat)
        {
            var sahmies = _sahmieQueryRepository.GetSahmiesAsync(new RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies.GetSahmiesQuery()
            { SarfaslId = sarfasl.Id }).Result;
            if (sahmies.Data.Count() == 0)
            {
                foreach (var organSarfasl in sarfasl.OrganSarfasls)
                {
                    organSarfasl.Delete();
                }
            }
        }
        else
        {
            if (sarfasl.OrganSarfasls.Count() > 0)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_CANNOTDELETE_ENTITYFOUND, TranslatorKeys.Sarfasl, TranslatorKeys.OrganSarfasl]);
                return Result(ApplicationServiceStatus.ValidationError);
            }
        }

            sarfasl.Delete();
        #endregion
        _logger.Information("DeleteSarfaslCommand :   {@response}  ", period);

        #region Commit
        await _commandRepository.CommitAsync();
        #endregion

        return Ok();
    }
    #endregion
}
