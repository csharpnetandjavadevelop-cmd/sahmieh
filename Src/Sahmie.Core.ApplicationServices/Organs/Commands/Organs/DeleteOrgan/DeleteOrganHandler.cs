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

namespace Sahmie.Core.ApplicationServices.Organs.Commands.Organs.DeleteOrgan;

public class DeleteOrganHandler : CommandHandler<DeleteOrganCommand>
{
    #region DI & Ctor
    private static readonly ILogger _logger = Log.ForContext(typeof(DeleteOrganHandler));
    private readonly IGetOrganGraph _getOrganGraph;
    private readonly IOrganCommandRepository _commandRepository;
    private readonly ITranslator translator;

    public DeleteOrganHandler(MaadServices maadServices,
                                     IGetOrganGraph getOrganGraph,
                                     IOrganCommandRepository commandRepository,
                                     ITranslator translator)
        : base(maadServices)
    {
        _getOrganGraph = getOrganGraph;
        _commandRepository = commandRepository;
        this.translator = translator;
    }

    public override bool Equals(object? obj)
    {
        return obj is DeleteOrganHandler handler &&
               EqualityComparer<IGetOrganGraph>.Default.Equals(_getOrganGraph, handler._getOrganGraph);
    }
    #endregion

    #region Handle
    public override async Task<CommandResult> Handle(DeleteOrganCommand request)
    {
        _logger.Information("DeleteOrganCommand :   {@request}  ", request);

        #region Get Organ Graph
        GetOrganGraphInputModel getOrganGraphModle = new()
        {
            Id = request.Id
        };
        var organResult = await _getOrganGraph.GetGraph(model: getOrganGraphModle);
        if (!organResult.IsSuccess)
        {
            foreach (var error in organResult.Errors)
            {
                AddMessage(error.Message, error.Parameters);
            }
            return Result(ApplicationServiceStatus.ValidationError);
        }
        var organ = organResult.Result;
        if (organ == null)
        {
            AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganId]);
            return Result(ApplicationServiceStatus.ValidationError);
        }

        long[] typeOrgans = [3, 4, 5, 6];
        if (typeOrgans.ToList().Contains(organ.TypeOrganId))
        {
            AddMessage(TranslatorKeys.VALIDATION_ERROR_OrganCanNotDelete);
            return Result(ApplicationServiceStatus.ValidationError);
        }

        organ.Delete();
        #endregion
        _logger.Information("DeleteOrganCommand :   {@response}  ", organ);

        #region Commit
        await _commandRepository.CommitAsync();
        #endregion

        return Ok();
    }
    #endregion
}
