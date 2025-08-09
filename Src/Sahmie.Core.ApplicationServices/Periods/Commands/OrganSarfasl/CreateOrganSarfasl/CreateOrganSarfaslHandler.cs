using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Extentions;
using Maad.Utilities.Services.Localizations;
using Microsoft.Extensions.Configuration;
using Sahmie.Core.ApplicationServices.Users.DomainServices.SSO;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.DomainServices.PeriodDomainService;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Users.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Serilog;
using System.Text.Json;
using static Sahmie.Core.ApplicationServices.Users.DomainServices.SSO.SSO;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.OrganSarfasl.CreateOrganSarfasl
{
    public class CreateOrganSarfaslHandler : CommandHandler<CreateOrganSarfaslCommand, long>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateOrganSarfaslHandler));
        private readonly IUserCommandRepository _userCommandRepository;
        private readonly IPeriodQueryRepository _periodQueryRepository;
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IPeriodDomainService periodDomainService;
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly IConfiguration _configuration;
        private readonly IGetUserGraph _getUserGraph;
        private readonly ITranslator translator;

        public CreateOrganSarfaslHandler(MaadServices maadServices
                        , IPeriodCommandRepository commandRepository
                        , IGetPeriodGraph getServiceGraph,
ITranslator translator,
IUserQueryRepository userQueryRepository,
IGetUserGraph getUserGraph,
IUserCommandRepository userCommandRepository,
IConfiguration configuration,
IPeriodQueryRepository periodQueryRepository,
IPeriodDomainService periodDomainService) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _getServiceGraph = getServiceGraph;
            this.translator = translator;
            _userQueryRepository = userQueryRepository;
            _getUserGraph = getUserGraph;
            _userCommandRepository = userCommandRepository;
            _configuration = configuration;
            _periodQueryRepository = periodQueryRepository;
            this.periodDomainService = periodDomainService;
        }

        #endregion
        public override async Task<CommandResult<long>> Handle(CreateOrganSarfaslCommand request)
        {
            _logger.Information("CreateOrganSarfaslCommand : {@request} ", request);

            var resOrganSarfasl = await periodDomainService.CreateOrganSarFasl(new RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl.CreateOrganSarfaslCommand()
            {
                ProvinceId = request.ProvinceId,
                SahmiehCount = request.SahmiehCount,
                SarfaslId = request.SarfaslId,
                ManagerUser = new RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl.CreateOrganSarfaslUser()
                {
                    FirstName = request.ManagerUser.FirstName,
                    LastName = request.ManagerUser.LastName,
                    Id = request.ManagerUser.Id,
                    MobileNo = request.ManagerUser.MobileNo,
                    NationalCode = request.ManagerUser.NationalCode,
                }
            });

            if (!resOrganSarfasl.IsSuccess)
            {
                foreach (var error in resOrganSarfasl.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            return Ok(resOrganSarfasl.Result.Id);

            var sarfasl_ = await _periodQueryRepository.GetSarfaslByIdAsync(request.SarfaslId);
            var subperiod_ = await _periodQueryRepository.GetSubPeriodByIdAsync(sarfasl_.SubPeriodId);
            var period_ = await _periodQueryRepository.GetPeriodByIdAsync(subperiod_.PeriodId);

            #region Check Is Valid For Create;

            GetPeriodGraphInputModel getPeriodGraphInputModel = new()
            {
                Id = period_.Id,
                IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel()
                {
                    Id = subperiod_.Id,
                    NeedAll = true,
                    IncludeSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSarfaslModel()
                    {
                        Id = request.SarfaslId,
                        IncludeOrganSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeOrganSarfaslModel()
                        { NeedAll = true }
                    }
                }
            };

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
            if (period.SubPeriods == null || period.SubPeriods.Count() == 0)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganSarfasl]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            var subPeriod = period.SubPeriods.Single(sp => sp.Id == subperiod_.Id /*request.SubPeriodId*/);
            if (subPeriod == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            if (subPeriod.Sarfasls == null || subPeriod.Sarfasls.Count() == 0)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganSarfasl]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            var sarfasl = subPeriod.Sarfasls.Single(s => s.Id == request.SarfaslId);
            if (sarfasl == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sarfasl]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            //var Organsargasl = sarfasl.OrganSarfasls.Single(o => o.ProvinceId == request.ProvinceId);
            //if(Organsargasl != null)
            //{
            //    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_IS_DUPLICATED, TranslatorKeys.OrganSarfasl]);
            //    return Result(0, ApplicationServiceStatus.ValidationError);
            //}

            var SumSahmiehCountORganSarfasl = sarfasl.OrganSarfasls.Sum(s => s.SahmiehCount);
            if (SumSahmiehCountORganSarfasl + request.SahmiehCount > sarfasl.SahmiehCount)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_SahmieCountSarfasl_IsOver]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }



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
                    user.update(new Domain.Users.Parameters.UserUpdateParameter(request.ManagerUser.MobileNo, sarfasl_.OrganId, request.ProvinceId));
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
                //var getUser_Id = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { Id = request.ManagerUser.Id });
                //getFromSSOByMobile
                SSO sso = new SSO(_configuration);
                var ssoUser = await sso.GetUserAsync(request.ManagerUser.MobileNo);
                if (Convert.ToBoolean(ssoUser.isError))
                {
                    return Result(0, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);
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
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }
                resClaims resClaims = JsonSerializer.Deserialize<resClaims>(resultClaims.errorMessage);
                //string firstName = "", lastName = "", nationalId = "";
                var Checkfirstname = resClaims.claims.Single(s => s.claimType.ToLower() == "firstname").claimValue.Trim().Replace(" ", "").ToYekeArabic() == request.ManagerUser.FirstName.Trim().Replace(" ", "").ToYekeArabic();
                var Checklastname = resClaims.claims.Single(s => s.claimType.ToLower() == "lastname").claimValue.Trim().Replace(" ", "").ToYekeArabic() == request.ManagerUser.LastName.Trim().Replace(" ", "").ToYekeArabic();
                var Checknationalid = resClaims.claims.Single(s => s.claimType.ToLower() == "nationalid").claimValue == request.ManagerUser.NationalCode.Trim().Replace(" ", "");
                if (!Checkfirstname || !Checklastname || !Checknationalid)
                {
                    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.FirstName)]);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }
                //foreach (var claim in resClaims.claims)
                //{
                //    switch (claim.claimType.ToLower())
                //    {
                //        case "firstname":
                //            if (request.ManagerUser.FirstName.Trim().Replace(" ", "").ToYekeArabic() != claim.claimValue.Trim().Replace(" ", "").ToYekeArabic())
                //            {
                //                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.FirstName)]);
                //                return Result(0, ApplicationServiceStatus.ValidationError);
                //            }
                //            continue;
                //        case "lastname":
                //            if (request.ManagerUser.LastName.Trim().Replace(" ", "").ToYekeArabic() != claim.claimValue.Trim().Replace(" ", "").ToYekeArabic())
                //            {
                //                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.LastName)]);
                //                return Result(0, ApplicationServiceStatus.ValidationError);
                //            }
                //            continue;
                //        case "nationalid":
                //            if (request.ManagerUser.NationalCode.Trim().Replace(" ", "").ToYekeArabic() != claim.claimValue.Trim().Replace(" ", "").ToYekeArabic())
                //            {
                //                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.NationalCode)]);
                //                return Result(0, ApplicationServiceStatus.ValidationError);
                //            }
                //            continue;
                //        default:
                //            break;
                //    }
                //}
                UserCreateParameter createUserParameter = new UserCreateParameter(request.ManagerUser.NationalCode, request.ManagerUser.FirstName, request.ManagerUser.LastName, request.ManagerUser.MobileNo, 0, request.ProvinceId, sarfasl_.OrganId);

                DomainBusinessResult<User> res = User.Create(createUserParameter);

                if (!res.IsSuccess)
                {
                    AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }

                res.Result.AssignRole(3);

                _userCommandRepository.Insert(res.Result);
                _userCommandRepository.Commit();

                userid = res.Result.Id;
            }

            OrganSarfaslCreateParameter createParameter = new OrganSarfaslCreateParameter(period.Id,
                                                                                          subPeriod.Id,
                                                                                          sarfasl.OrganId,
                                                                                          request.ProvinceId,
                                                                                          request.SahmiehCount,
                                                                                          userid,
                                                                                          request.SarfaslId);/*request.PeriodId, request.SubPeriodId, request.OrganId*/

            var organSarfasl = period.AddOrganSarfasl(createParameter);
            if (organSarfasl == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganSarfasl]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            if (!organSarfasl.IsSuccess)
            {
                foreach (var error in organSarfasl.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            _logger.Information($"CreateOrganSarfaslCommand : {createParameter} ");
            #endregion

            #region Commit
            await _commandRepository.CommitAsync();
            #endregion

            return Ok(organSarfasl.Result.Id);
        }
    }
}
