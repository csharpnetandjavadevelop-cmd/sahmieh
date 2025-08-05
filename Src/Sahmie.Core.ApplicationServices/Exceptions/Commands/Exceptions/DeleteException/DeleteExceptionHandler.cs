using Serilog;
using Maad.Utilities;
using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.DeleteSubPeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.DeletePeriod;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.DeleteOrgan;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.ApplicationServices.Periods.Commands.OrganSarfasl.DeleteOrganSarfasl;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Contract.Exceptions.DomainServices.GetExceptionGraph;
using Sahmie.Core.Contract.Exceptions.Commands;
using Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.DeleteException;

namespace Sahmie.Core.ApplicationServices.Exceptions.Commands.Exceptions.DeleteException;

public class DeleteExceptionHandler : CommandHandler<DeleteExceptionCommand>
{
    #region DI & Ctor
    private static readonly ILogger _logger = Log.ForContext(typeof(DeleteExceptionHandler));
    private readonly IGetExceptionGraph _getExceptionGraph;
    private readonly IExceptionCommandRepository _commandRepository;
    private readonly ITranslator translator;

    public DeleteExceptionHandler(MaadServices maadServices,
                                     IGetExceptionGraph getExceptionGraph,
                                     IExceptionCommandRepository commandRepository,
                                     ITranslator translator)
        : base(maadServices)
    {
        _getExceptionGraph = getExceptionGraph;
        _commandRepository = commandRepository;
        this.translator = translator;
    }

    public override bool Equals(object? obj)
    {
        return obj is DeleteExceptionHandler handler &&
               EqualityComparer<IGetExceptionGraph>.Default.Equals(_getExceptionGraph, handler._getExceptionGraph);
    }
    #endregion

    #region Handle
    public override async Task<CommandResult> Handle(DeleteExceptionCommand request)
    {
        _logger.Information("DeleteExceptionCommand :   {@request}  ", request);

        #region Get Organ Graph
        GetExceptionGraphInputModel getExceptionGraphModle = new()
        {
            Id = request.Id
        };
        var ExceptioneResult = await _getExceptionGraph.GetGraph(model: getExceptionGraphModle);
        if (!ExceptioneResult.IsSuccess)
        {
            foreach (var error in ExceptioneResult.Errors)
            {
                AddMessage(error.Message, error.Parameters);
            }
            return Result(ApplicationServiceStatus.ValidationError);
        }
        var exceptions = ExceptioneResult.Result;
        if (exceptions == null)
        {
            AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganId]);
            return Result(ApplicationServiceStatus.ValidationError);
        }
         
        exceptions.Delete();
        #endregion
        _logger.Information("DeleteExceptionCommand :   {@response}  ", exceptions);

        #region Commit
        await _commandRepository.CommitAsync();
        #endregion

        return Ok();
    }
    #endregion
}
