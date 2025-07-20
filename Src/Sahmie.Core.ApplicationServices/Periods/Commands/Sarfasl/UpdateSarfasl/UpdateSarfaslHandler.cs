using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Users.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.UpdateSarfasl;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Sarfasl.UpdateSarfasl
{
    public class UpdateSarfaslHandler : CommandHandler<UpdateSarfaslCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateSarfaslHandler));
        private readonly IPeriodQueryRepository _serviceQueryRepository;
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IUserCommandRepository _userCommandRepository;
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly IGetUserGraph _getUserGraph;
        private readonly ITranslator translator;

        public UpdateSarfaslHandler(MaadServices maadServices, IGetPeriodGraph getServiceGraph
            , IPeriodCommandRepository commandRepository, IPeriodQueryRepository serviceQueryRepository
            , ITranslator translator, IUserCommandRepository userCommandRepository, IUserQueryRepository userQueryRepository, IGetUserGraph getUserGraph) : base(maadServices)
        {
            _getServiceGraph = getServiceGraph;
            _commandRepository = commandRepository;
            _serviceQueryRepository = serviceQueryRepository;
            this.translator = translator;
            _userCommandRepository = userCommandRepository;
            _userQueryRepository = userQueryRepository;
            _getUserGraph = getUserGraph;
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
                        return Result(ApplicationServiceStatus.ValidationError);
                    }
                }
            }
            else
            {
                var getUser_Id = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { Id = request.ManagerUser.Id });
                if (getUser_Id.Data.Count() == 0)
                {
                    UserCreateParameter createUserParameter = new UserCreateParameter(request.ManagerUser.NationalCode, request.ManagerUser.FirstName, request.ManagerUser.LastName, request.ManagerUser.MobileNo, 0, 0);

                    DomainBusinessResult<User> res = User.Create(createUserParameter);

                    if (!res.IsSuccess)
                    {
                        AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                        return Result(ApplicationServiceStatus.ValidationError);
                    }
                    _userCommandRepository.Insert(res.Result);
                }
                else
                {
                    AddMessage(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.NationalCode);
                    return Result(ApplicationServiceStatus.ValidationError);
                }

            }

            SarfaslUpdateParameter updateParameter = new SarfaslUpdateParameter(request.Id, request.SubPeriodId, request.Title, request.OrganId, request.IsActive, request.SahmiehCount, request.ManagerUser.Id, request.TypeRegistry, request.NotDispatchYears/*, request.KargroupId*/, request.IsFollowParent);


            period.updateSarfasl(updateParameter);
            _logger.Information($"UpdateSarfaslCommand :  {period}  ");

            #region Commit

            await _userCommandRepository.CommitAsync();
            await _commandRepository.CommitAsync();

            #endregion

            #region Update Cache

            //await _serviceQueryRepository.UpdateServicesCacheAsync();

            #endregion

            return Ok();
        }
    }
}
