using Serilog;
using Maad.Utilities;
using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.DeleteSubPeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.DeletePeriod;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Periods.DeletePeriod;

public class DeletePeriodHandler : CommandHandler<DeletePeriodCommand>
{
    #region DI & Ctor
    private static readonly ILogger _logger = Log.ForContext(typeof(DeletePeriodHandler));
    private readonly IGetPeriodGraph _getPeriodGraph;
    private readonly IPeriodCommandRepository _commandRepository;
    private readonly ITranslator translator;

    public DeletePeriodHandler(MaadServices maadServices,
                                     IGetPeriodGraph getPeriodGraph,
                                     IPeriodCommandRepository commandRepository,
                                     ITranslator translator)
        : base(maadServices)
    {
        _getPeriodGraph = getPeriodGraph;
        _commandRepository = commandRepository;
        this.translator = translator;
    }

    public override bool Equals(object? obj)
    {
        return obj is DeletePeriodHandler handler &&
               EqualityComparer<IGetPeriodGraph>.Default.Equals(_getPeriodGraph, handler._getPeriodGraph);
    }
    #endregion

    #region Handle
    public override async Task<CommandResult> Handle(DeletePeriodCommand request)
    {
        _logger.Information("DeletePeriodCommand :   {@request}  ", request);

        #region Get SubPeriod Graph
        GetPeriodGraphInputModel getPeriodGraphModle = new()
        {
            Id = request.Id,
            IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel() { NeedAll = true }
        };
        var periodResult = await _getPeriodGraph.GetGraph(model: getPeriodGraphModle);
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

        if (period.SubPeriods.Count() > 0)
        {
            AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_CANNOTDELETE_ENTITYFOUND, nameof(Period), nameof(period.SubPeriods)]);
            return Result(ApplicationServiceStatus.ValidationError);
        }

        period.Delete();
        #endregion
        _logger.Information("DeletePeriodCommand :   {@response}  ", period);

        #region Commit
        await _commandRepository.CommitAsync();
        #endregion

        return Ok();
    }
    #endregion
}
