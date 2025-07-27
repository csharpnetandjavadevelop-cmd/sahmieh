using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.UpdateSubPeriod;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.SubPeriods.UpdateSubPeriod
{
    public class UpdateSubPeriodHandler : CommandHandler<UpdateSubPeriodCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateSubPeriodHandler));
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IPeriodQueryRepository _serviceQueryRepository;
        private readonly ITranslator translator;

        public UpdateSubPeriodHandler(MaadServices maadServices, IGetPeriodGraph getServiceGraph
            , IPeriodCommandRepository commandRepository, IPeriodQueryRepository serviceQueryRepository, ITranslator translator) : base(maadServices)
        {
            _getServiceGraph = getServiceGraph;
            _commandRepository = commandRepository;
            _serviceQueryRepository = serviceQueryRepository;
            this.translator = translator;
        }

        #endregion
        public override async Task<CommandResult> Handle(UpdateSubPeriodCommand request)
        {
            _logger.Information("UpdateSubPeriodCommand :   {@request}  ", request);

            #region Get ConfigAction Graph
            GetPeriodGraphInputModel getPeriodGraphInputModel = new()
            {
                Id = request.PeriodId,
                IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel { Id = request.Id },
            };


            var periodResult = await _getServiceGraph.GetGraph(model: getPeriodGraphInputModel);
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

            #endregion

            SubPeriodUpdateParameter updateParameter = new SubPeriodUpdateParameter(request.Id, request.FromDate, request.ToDate, request.Title, request.Description, request.PeriodId);


            period.updateSubPeriod(updateParameter);
            _logger.Information($"UpdateSubPeriodCommand :  {period}  ");

            #region Commit

            await _commandRepository.CommitAsync();

            #endregion

            #region Update Cache

            //await _serviceQueryRepository.UpdateServicesCacheAsync();

            #endregion

            return Ok();
        }
    }
}
