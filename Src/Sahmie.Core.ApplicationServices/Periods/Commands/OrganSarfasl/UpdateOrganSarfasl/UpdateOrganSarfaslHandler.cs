using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.UpdateOrganSarfasl;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.OrganSarfasl.UpdateOrganSarfasl
{
    public class UpdateOrganSarfaslHandler : CommandHandler<UpdateOrganSarfaslCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateOrganSarfaslHandler));
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IPeriodQueryRepository _serviceQueryRepository;
        //private readonly ITranslator translator;

        public UpdateOrganSarfaslHandler(MaadServices maadServices, IGetPeriodGraph getServiceGraph
            , IPeriodCommandRepository commandRepository, IPeriodQueryRepository serviceQueryRepository) : base(maadServices)
        {
            _getServiceGraph = getServiceGraph;
            _commandRepository = commandRepository;
            _serviceQueryRepository = serviceQueryRepository;
            //this.translator = translator;
        }

        #endregion
        public override async Task<CommandResult> Handle(UpdateOrganSarfaslCommand request)
        {
            _logger.Information("UpdateOrganSarfaslCommand :   {@request}  ", request);

            #region Get Period Graph
            GetPeriodGraphInputModel getPeriodGraphInputModel = new()
            {
                Id = request.PeriodId,
                IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel()
                {
                    Id = request.SubPeriodId,
                    IncludeSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSarfaslModel()
                    {
                        Id = request.SarfaslId,
                        IncludeOrganSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeOrganSarfaslModel()
                        { Id = request.Id }
                    }
                }
            };
            #endregion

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

            ArgumentNullException.ThrowIfNull(period);
            ArgumentNullException.ThrowIfNull(period.SubPeriods);

            var subPeriod = period.SubPeriods.Single(sp => sp.Id == request.SubPeriodId);
            ArgumentNullException.ThrowIfNull(subPeriod);
            ArgumentNullException.ThrowIfNull(subPeriod.Sarfasls);

            var sarfasl = subPeriod.Sarfasls.Single(s => s.Id == request.SarfaslId);
            ArgumentNullException.ThrowIfNull(sarfasl);

            OrganSarfaslCreateParameter createParameter = new OrganSarfaslCreateParameter(request.PeriodId, request.SubPeriodId, request.OrganId, request.ProvinceId, request.SahmiehCount, request.ManagerUserId, request.SarfaslId);

            var organSarfasl = sarfasl.OrganSarfasls.Single(os => os.Id == request.Id);
            ArgumentNullException.ThrowIfNull(organSarfasl);

            OrganSarfaslUpdateParameter updateParameter = new OrganSarfaslUpdateParameter(request.Id, request.PeriodId, request.SubPeriodId, request.OrganId, request.ProvinceId, request.SahmiehCount, request.ManagerUserId, request.SarfaslId);


            period.UpdateOrganSarfasl(updateParameter);
            _logger.Information($"UpdateOrganSarfaslCommand :  {period}  ");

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
