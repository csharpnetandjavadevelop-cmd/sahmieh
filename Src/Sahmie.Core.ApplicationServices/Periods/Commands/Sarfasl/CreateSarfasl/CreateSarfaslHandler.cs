using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Users.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Sarfasl.CreateSarfasl
{
    public class CreateSarfaslHandler : CommandHandler<CreateSarfaslCommand, long>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateSarfaslHandler));
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IUserCommandRepository _userCommandRepository;
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly IGetUserGraph _getUserGraph;
        private readonly ITranslator translator;

        public CreateSarfaslHandler(MaadServices maadServices
                        , IPeriodCommandRepository commandRepository
                        , IGetPeriodGraph getServiceGraph,
ITranslator translator,
IUserQueryRepository userQueryRepository,
IGetUserGraph getUserGraph,
IUserCommandRepository userCommandRepository) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _getServiceGraph = getServiceGraph;
            this.translator = translator;
            _userQueryRepository = userQueryRepository;
            _getUserGraph = getUserGraph;
            _userCommandRepository = userCommandRepository;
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

            var getUser_ssn = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { NationalCode = request.ManagerUser.NationalCode });
            //ArgumentNullException.ThrowIfNull(user);

            if (getUser_ssn != null && getUser_ssn.Data.Count() > 0)
            {
                if (getUser_ssn.Data.First().Id == request.ManagerUser.Id)
                {
                    GetUserGraphInputModel getUserGraphInputModel = new()
                    {
                        Id = request.ManagerUser.Id
                    };
                    var userResult = await _getUserGraph.GetGraph(model: getUserGraphInputModel);
                    var user = userResult.Result;
                    user.update(new Domain.Users.Parameters.UserUpdateParameter(request.ManagerUser.MobileNo));
                }
                else
                {
                    {
                        AddMessage(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.NationalCode);
                        return Result(0, ApplicationServiceStatus.ValidationError);
                    }
                }
            }
            else
            {
                var getUser_Id = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { Id = request.ManagerUser.Id });
                //getFromSSOByMobile
                if (getUser_Id.Data.Count() == 0)
                {
                    UserCreateParameter createUserParameter = new UserCreateParameter(request.ManagerUser.NationalCode, request.ManagerUser.FirstName, request.ManagerUser.LastName, request.ManagerUser.MobileNo, 0, 0);

                    DomainBusinessResult<User> res = User.Create(createUserParameter);

                    if (!res.IsSuccess)
                    {
                        AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                        return Result(0, ApplicationServiceStatus.ValidationError);
                    }
                    _userCommandRepository.Insert(res.Result);
                }
                else
                {
                    AddMessage(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.NationalCode);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }

            }

            SarfaslCreateParameter createParameter = new SarfaslCreateParameter(request.SubPeriodId, request.Title, request.OrganId, request.IsActive, request.SahmiehCount, request.ManagerUser.Id, request.TypeRegistry, request.NotDispatchYears/*, request.KargroupId*/, request.IsFollowParent);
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
            await _userCommandRepository.CommitAsync();
            await _commandRepository.CommitAsync();
            #endregion

            return Ok(sarfasl.Result.Id);
        }
    }
}
