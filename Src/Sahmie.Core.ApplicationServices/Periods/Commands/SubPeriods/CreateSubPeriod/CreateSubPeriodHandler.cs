using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.CreateSubPeriod;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.SubPeriods.CreateSubPeriod
{
    public class CreateSubPeriodHandler : CommandHandler<CreateSubPeriodCommand, long>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateSubPeriodHandler));
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly ITranslator translator;

        public CreateSubPeriodHandler(MaadServices maadServices
                        , IPeriodCommandRepository commandRepository
                        , IGetPeriodGraph getServiceGraph,
ITranslator translator) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _getServiceGraph = getServiceGraph;
            this.translator = translator;
        }

        #endregion
        public override async Task<CommandResult<long>> Handle(CreateSubPeriodCommand request)
        {
            _logger.Information("CreateSubPeriodCommand : {@request} ", request);

            #region Check Is Valid For Create;

            GetPeriodGraphInputModel getPeriodGraphInputModel = new()
            {
                Id = request.PeriodId
            };

            //var serviceDupResult = await _getServiceGraph.GetGraph(model);

            //TODO : Check For Duplicate

            var periodResult = await _getServiceGraph.GetGraph(model: getPeriodGraphInputModel);
            if (!periodResult.IsSuccess)
            {
                foreach (var error in periodResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(0, ApplicationServiceStatus.ValidationError);
            }
            var period = periodResult.Result;

            if (period == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Period]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            SubPeriodCreateParameter createParameter = new SubPeriodCreateParameter(request.FromDate, request.ToDate, request.Title, request.Description, request.PeriodId);

            //Validate validate = new Validate();
            //if (await validate.controllerTitleExists(service.Controllers, createParameter.title))
            //{
            //    throw new InvalidDataException(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(createParameter.title)]);
            //}
            var subPeriod = period.AddSubPeriod(createParameter);
            if (!subPeriod.IsSuccess)
            {
                foreach (var error in subPeriod.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            if (subPeriod == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            _logger.Information($"CreateSubPeriodCommand : {createParameter} ");
            #endregion

            #region Commit
            await _commandRepository.CommitAsync();
            #endregion

            return Ok(subPeriod.Result.Id);
        }
    }
}
