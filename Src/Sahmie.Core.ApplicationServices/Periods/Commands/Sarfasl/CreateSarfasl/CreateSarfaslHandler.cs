using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Sarfasl.CreateSarfasl
{
    public class CreateSarfaslHandler : CommandHandler<CreateSarfaslCommand, long>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateSarfaslHandler));
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly ITranslator translator;

        public CreateSarfaslHandler(MaadServices maadServices
                        , IPeriodCommandRepository commandRepository
                        , IGetPeriodGraph getServiceGraph,
ITranslator translator,
IUserQueryRepository userQueryRepository) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _getServiceGraph = getServiceGraph;
            this.translator = translator;
            _userQueryRepository = userQueryRepository;
        }

        #endregion
        public override async Task<CommandResult<long>> Handle(CreateSarfaslCommand request)
        {
            _logger.Information("CreateSarfaslCommand : {@request} ", request);

            #region Check Is Valid For Create;

            GetPeriodGraphInputModel getPeriodGraphInputModel = new()
            {
                Id = request.PeriodId,
                IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel() { Id = request.SubPeriodId }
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

            var user = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { Id = request.ManagerUserId });
            ArgumentNullException.ThrowIfNull(user);

            SarfaslCreateParameter createParameter = new SarfaslCreateParameter(request.SubPeriodId, request.Title, request.OrganId, request.IsActive, request.SahmiehCount, request.ManagerUserId, request.TypeRegistry, request.NotDispatchYears, request.KargroupId,request.IsFollowParent);
            var sarfasl = period.AddSarfasl(createParameter);
            if (!sarfasl.IsSuccess)
            {
                foreach (var error in sarfasl.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            ArgumentNullException.ThrowIfNull(sarfasl);
            ArgumentNullException.ThrowIfNull(sarfasl.Result);


            //Delete&InsertUserInRoleOrgan

            _logger.Information($"CreateSarfaslCommand : {createParameter} ");
            #endregion

            #region Commit
            await _commandRepository.CommitAsync();
            #endregion

            return Ok(sarfasl.Result.Id);
        }
    }
}
