using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.UpdateSarfasl;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Sarfasl.UpdateSarfasl
{
    public class UpdateSarfaslHandler : CommandHandler<UpdateSarfaslCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateSarfaslHandler));
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IPeriodQueryRepository _serviceQueryRepository;
        private readonly ITranslator translator;

        public UpdateSarfaslHandler(MaadServices maadServices, IGetPeriodGraph getServiceGraph
            , IPeriodCommandRepository commandRepository, IPeriodQueryRepository serviceQueryRepository
            , ITranslator translator) : base(maadServices)
        {
            _getServiceGraph = getServiceGraph;
            _commandRepository = commandRepository;
            _serviceQueryRepository = serviceQueryRepository;
            this.translator = translator;
        }

        #endregion
        public override async Task<CommandResult> Handle(UpdateSarfaslCommand request)
        {
            _logger.Information("UpdateSarfaslCommand :   {@request}  ", request);

            #region Get ConfigAction Graph
            GetPeriodGraphInputModel getPeriodGraphInputModel = new()
            {
                Id = request.PeriodId,
                IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel { Id = request.SubPeriodId },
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
            #endregion

            ArgumentNullException.ThrowIfNull(period);

            SarfaslUpdateParameter updateParameter = new SarfaslUpdateParameter(request.Id, request.SubPeriodId, request.Title, request.OrganId, request.IsActive, request.SahmiehCount, request.ManagerUserId, request.TypeRegistry, request.NotDispatchYears, request.KargroupId, request.IsFollowParent);


            period.updateSarfasl(updateParameter);
            _logger.Information($"UpdateSarfaslCommand :  {period}  ");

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
