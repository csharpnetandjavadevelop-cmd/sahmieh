using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.OrganSarfasl.CreateOrganSarfasl
{
    public class CreateOrganSarfaslHandler : CommandHandler<CreateOrganSarfaslCommand, long>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateOrganSarfaslHandler));
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly ITranslator translator;

        public CreateOrganSarfaslHandler(MaadServices maadServices
                        , IPeriodCommandRepository commandRepository
                        , IGetPeriodGraph getServiceGraph,
ITranslator translator) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _getServiceGraph = getServiceGraph;
            this.translator = translator;
        }

        #endregion
        public override async Task<CommandResult<long>> Handle(CreateOrganSarfaslCommand request)
        {
            _logger.Information("CreateOrganSarfaslCommand : {@request} ", request);

            #region Check Is Valid For Create;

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
                        { NeedAll = true }
                    }
                }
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

            ArgumentNullException.ThrowIfNull(period);
            ArgumentNullException.ThrowIfNull(period.SubPeriods);

            var subPeriod = period.SubPeriods.Single(sp => sp.Id == request.SubPeriodId);
            ArgumentNullException.ThrowIfNull(subPeriod);
            ArgumentNullException.ThrowIfNull(subPeriod.Sarfasls);

            var sarfasl = subPeriod.Sarfasls.Single(s => s.Id == request.SarfaslId);
            ArgumentNullException.ThrowIfNull(sarfasl);

            OrganSarfaslCreateParameter createParameter = new OrganSarfaslCreateParameter(request.PeriodId, request.SubPeriodId, request.OrganId, request.ProvinceId, request.SahmiehCount, request.ManagerUserId, request.SarfaslId);

            var organSarfasl = period.AddOrganSarfasl(createParameter);
            ArgumentNullException.ThrowIfNull(organSarfasl);

            if (!organSarfasl.IsSuccess)
            {
                foreach (var error in organSarfasl.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            ArgumentNullException.ThrowIfNull(organSarfasl.Result);

            _logger.Information($"CreateOrganSarfaslCommand : {createParameter} ");
            #endregion

            #region Commit
            await _commandRepository.CommitAsync();
            #endregion

            return Ok(organSarfasl.Result.Id);
        }
    }
}
