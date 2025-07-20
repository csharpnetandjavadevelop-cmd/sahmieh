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
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.OrganSarfasl.CreateOrganSarfasl
{
    public class CreateOrganSarfaslHandler : CommandHandler<CreateOrganSarfaslCommand, long>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateOrganSarfaslHandler));
        private readonly IUserCommandRepository _userCommandRepository;
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly IGetUserGraph _getUserGraph;
        private readonly ITranslator translator;

        public CreateOrganSarfaslHandler(MaadServices maadServices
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

            OrganSarfaslCreateParameter createParameter = new OrganSarfaslCreateParameter(request.PeriodId, request.SubPeriodId, request.OrganId, request.ProvinceId, request.SahmiehCount, request.ManagerUser.Id, request.SarfaslId);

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
