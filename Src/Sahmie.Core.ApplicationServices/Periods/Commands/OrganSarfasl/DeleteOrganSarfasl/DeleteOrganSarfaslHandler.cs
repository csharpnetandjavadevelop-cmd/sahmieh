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

namespace Sahmie.Core.ApplicationServices.Periods.Commands.OrganSarfasl.DeleteOrganSarfasl;

public class DeleteOrganSarfaslHandler : CommandHandler<DeleteOrganSarfaslCommand>
{
    #region DI & Ctor
    private static readonly ILogger _logger = Log.ForContext(typeof(DeleteOrganSarfaslHandler));
    private readonly IPeriodCommandRepository _commandRepository;
    private readonly ISahmieQueryRepository _sahmieQueryRepository;
    private readonly IGetPeriodGraph _getSericeGraph;
    private readonly ITranslator translator;

    public DeleteOrganSarfaslHandler(MaadServices maadServices,
                                     IGetPeriodGraph getServiceGraph,
                                     IPeriodCommandRepository commandRepository,
                                     ITranslator translator,
                                     ISahmieQueryRepository sahmieQueryRepository)
        : base(maadServices)
    {
        _getSericeGraph = getServiceGraph;
        _commandRepository = commandRepository;
        this.translator = translator;
        _sahmieQueryRepository = sahmieQueryRepository;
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

        #region Get SubPeriod Graph
        GetPeriodGraphInputModel getPeriodGraphModle = new()
        {
            Id = request.PeriodId,
            IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel()
            {
                Id = request.SubPeriodId,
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
        ArgumentNullException.ThrowIfNull(period);
        var subPeriod = period.SubPeriods.Where(c => c.Id == request.SubPeriodId).SingleOrDefault();
        ArgumentNullException.ThrowIfNull(subPeriod);
        var sarfasl = subPeriod.Sarfasls.Where(sarfasl => sarfasl.Id == request.SarfaslId).SingleOrDefault();
        ArgumentNullException.ThrowIfNull(sarfasl);
        var organSarfasl = sarfasl.OrganSarfasls.Where(organSarfasl => organSarfasl.Id == request.Id).SingleOrDefault();
        ArgumentNullException.ThrowIfNull(organSarfasl);

        var sahmies = _sahmieQueryRepository.GetSahmiesAsync(new RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies.GetSahmiesQuery() { OrganSarfaslId = organSarfasl.Id }).Result;
        if (sahmies.Data.Count() > 0)
        {
            AddMessage(TranslatorKeys.VALIDATION_ERROR_OrganSarfaslHasSahmie);
            return Result(ApplicationServiceStatus.ValidationError);
        }
        organSarfasl.Delete();
        #endregion
        _logger.Information("DeleteOrganSarfaslCommand :   {@response}  ", period);

        #region Commit
        await _commandRepository.CommitAsync();
        #endregion

        return Ok();
    }
    #endregion
}
