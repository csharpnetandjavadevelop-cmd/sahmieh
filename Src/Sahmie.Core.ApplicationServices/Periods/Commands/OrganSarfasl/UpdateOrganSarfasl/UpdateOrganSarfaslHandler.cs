using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Extentions;
using Maad.Utilities.Services.Localizations;
using Microsoft.Extensions.Configuration;
using Sahmie.Core.ApplicationServices.Users.DomainServices.SSO;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Users.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.UpdateOrganSarfasl;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Serilog;
using System.Text.Json;
using static Sahmie.Core.ApplicationServices.Users.DomainServices.SSO.SSO;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.OrganSarfasl.UpdateOrganSarfasl
{
    public class UpdateOrganSarfaslHandler : CommandHandler<UpdateOrganSarfaslCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateOrganSarfaslHandler));
        private readonly ISahmieQueryRepository _sahmieQueryRepository;
        private readonly IPeriodQueryRepository _periodQueryRepository;
        private readonly IUserCommandRepository _userCommandRepository;
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IGetPeriodGraph _getPeriodGraph;
        private readonly IConfiguration _configuration;
        private readonly IGetUserGraph _getUserGraph;
        private readonly ITranslator translator;

        public UpdateOrganSarfaslHandler(MaadServices maadServices, IGetPeriodGraph getPeriodGraph
            , IPeriodCommandRepository commandRepository, IPeriodQueryRepository periodQueryRepository, IUserCommandRepository userCommandRepository, IGetUserGraph getUserGraph, IUserQueryRepository userQueryRepository, IConfiguration configuration, ITranslator translator, ISahmieQueryRepository sahmieQueryRepository) : base(maadServices)
        {
            _getPeriodGraph = getPeriodGraph;
            _commandRepository = commandRepository;
            _periodQueryRepository = periodQueryRepository;
            _userCommandRepository = userCommandRepository;
            _getUserGraph = getUserGraph;
            _userQueryRepository = userQueryRepository;
            _configuration = configuration;
            this.translator = translator;
            _sahmieQueryRepository = sahmieQueryRepository;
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
                        //Id = request.SarfaslId,
                        NeedAll = true,
                        IncludeOrganSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeOrganSarfaslModel()
                        { Id = request.Id }
                    }
                }
            };
            #endregion

            var periodResult = await _getPeriodGraph.GetGraph(model: getPeriodGraphInputModel);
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
            if (period.SubPeriods == null || period.SubPeriods.Count() == 0)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganSarfasl]);
                return Result(ApplicationServiceStatus.ValidationError);
            }

            var subPeriod = period.SubPeriods.Single(sp => sp.Id == request.SubPeriodId);
            if (subPeriod == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod]);
                return Result(ApplicationServiceStatus.ValidationError);
            }

            if (subPeriod.Sarfasls == null || subPeriod.Sarfasls.Count() == 0)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganSarfasl]);
                return Result(ApplicationServiceStatus.ValidationError);
            }

            //var sarfasl = subPeriod.Sarfasls.Single(s => s.Id == request.SarfaslId);
            //if (sarfasl == null)
            //{
            //    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sarfasl]);
            //    return Result(ApplicationServiceStatus.ValidationError);
            //}

            var organSarfasl_ = await _periodQueryRepository.GetOrganSarfaslByIdAsync(request.Id);

            var sarfasl = subPeriod.Sarfasls.Single(s => s.Id == organSarfasl_.SarfaslId);

            //var sarfasl = subPeriod.Sarfasls.Single(s => s.OrganSarfasls.Where(os => os.Id == request.Id).Count() > 0);
            //if (sarfasl == null)
            //{
            //    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sarfasl]);
            //    return Result(ApplicationServiceStatus.ValidationError);
            //}

            var organSarfasl = sarfasl.OrganSarfasls.Single(os => os.Id == request.Id);
            if (organSarfasl == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganSarfasl]);
                return Result(ApplicationServiceStatus.ValidationError);
            }

            if (sarfasl.Id != request.SarfaslId)
            {
                var sahmies = _sahmieQueryRepository.GetSahmiesAsync(new RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies.GetSahmiesQuery()
                { SarfaslId = sarfasl.Id }).Result;
                if (sahmies == null && sahmies.Data.Count() > 0)
                {
                    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_Sahmie_FOUND]);
                    return Result(ApplicationServiceStatus.ValidationError);
                }
            }

            var sarfasl_new = await _periodQueryRepository.GetSarfaslByIdAsync(request.SarfaslId);

            var getUser_ssn = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { NationalCode = request.ManagerUser.NationalCode });
            //ArgumentNullException.ThrowIfNull(user);

            long userid = 0;

            if (getUser_ssn != null && getUser_ssn.Data.Count() > 0)
            {
                userid = getUser_ssn.Data.First().Id;
                if (getUser_ssn.Data.First().Id == request.ManagerUser.Id)
                {
                    GetUserGraphInputModel getUserGraphInputModel = new()
                    {
                        Id = request.ManagerUser.Id
                    };
                    var userResult = await _getUserGraph.GetGraph(model: getUserGraphInputModel);
                    var user = userResult.Result;
                    user.update(new Domain.Users.Parameters.UserUpdateParameter(request.ManagerUser.MobileNo, sarfasl_new.OrganId, organSarfasl.ProvinceId));
                    //1=admin,2=organ,3=operator
                    user.updateUserInRoles(3);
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
                //var getUser_Id = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { Id = request.ManagerUser.Id });
                //getFromSSOByMobile
                SSO sso = new SSO(_configuration);
                var ssoUser = await sso.GetUserAsync(request.ManagerUser.MobileNo);
                if (Convert.ToBoolean(ssoUser.isError))
                {
                    return Result(Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);
                }

                resUser result = JsonSerializer.Deserialize<resUser>(ssoUser.errorMessage);

                GetSSOUserByMobileResponse user = new GetSSOUserByMobileResponse
                {
                    userName = result.users.FirstOrDefault().userName,
                    email = result.users.FirstOrDefault().email,
                    emailConfirmed = result.users.FirstOrDefault().emailConfirmed,
                    phoneNumber = result.users.FirstOrDefault().phoneNumber,
                    phoneNumberConfirmed = result.users.FirstOrDefault().phoneNumberConfirmed,
                    lockoutEnabled = result.users.FirstOrDefault().lockoutEnabled,
                    twoFactorEnabled = result.users.FirstOrDefault().twoFactorEnabled,
                    accessFailedCount = result.users.FirstOrDefault().accessFailedCount,
                    lockoutEnd = result.users.FirstOrDefault().lockoutEnd,
                    id = result.users.FirstOrDefault().id,
                };

                var resultClaims = await sso.GetUserClaimsAsync(user.id);
                if (Convert.ToBoolean(resultClaims.isError))
                {
                    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.Id)]);
                    return Result(ApplicationServiceStatus.ValidationError);
                }
                resClaims resClaims = JsonSerializer.Deserialize<resClaims>(resultClaims.errorMessage);
                //string firstName = "", lastName = "", nationalId = "";
                foreach (var claim in resClaims.claims)
                {
                    switch (claim.claimType.ToLower())
                    {
                        case "firstname":
                            if (request.ManagerUser.FirstName.Trim().Replace(" ", "").ToYekeArabic() != claim.claimValue.ToYekeArabic())
                            {
                                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.FirstName)]);
                                return Result(ApplicationServiceStatus.ValidationError);
                            }
                            continue;
                        case "lastname":
                            if (request.ManagerUser.LastName.Trim().Replace(" ", "").ToYekeArabic() != claim.claimValue.ToYekeArabic())
                            {
                                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.LastName)]);
                                return Result(ApplicationServiceStatus.ValidationError);
                            }
                            continue;
                        case "nationalid":
                            if (request.ManagerUser.NationalCode.Trim().Replace(" ", "").ToYekeArabic() != claim.claimValue.ToYekeArabic())
                            {
                                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.NationalCode)]);
                                return Result(ApplicationServiceStatus.ValidationError);
                            }
                            continue;
                        default:
                            break;
                    }
                }
                UserCreateParameter createUserParameter = new UserCreateParameter(request.ManagerUser.NationalCode, request.ManagerUser.FirstName, request.ManagerUser.LastName, request.ManagerUser.MobileNo, 0, organSarfasl.ProvinceId, sarfasl_new.OrganId);

                DomainBusinessResult<User> res = User.Create(createUserParameter);

                if (!res.IsSuccess)
                {
                    AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                    return Result(ApplicationServiceStatus.ValidationError);
                }
                //1=admin,2=organ,3=operator
                res.Result.AssignRole(3);

                _userCommandRepository.Insert(res.Result);
                _userCommandRepository.Commit();

                userid = res.Result.Id;

            }

            OrganSarfaslUpdateParameter updateParameter = new OrganSarfaslUpdateParameter(request.Id, request.PeriodId, request.SubPeriodId, sarfasl_new.OrganId/*, request.ProvinceId*/, request.SahmiehCount, userid, request.SarfaslId);

            var result_ = period.UpdateOrganSarfasl(updateParameter);
            if (!result_.IsSuccess)
            {
                AddMessage(translator[result_.FirstError.Message, nameof(result_.FirstError)]);
                return Result(ApplicationServiceStatus.ValidationError);
            }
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
