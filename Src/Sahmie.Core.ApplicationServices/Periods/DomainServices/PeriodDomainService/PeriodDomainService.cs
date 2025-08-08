using Azure.Core;
using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities.Extentions;
using Maad.Utilities.Services.Localizations;
using Microsoft.Extensions.Configuration;
using Sahmie.Core.ApplicationServices.Periods.Commands.Sarfasl.CreateSarfasl;
using Sahmie.Core.ApplicationServices.Users.DomainServices.SSO;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.DomainServices.PeriodDomainService;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Users.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Serilog;
using System.Text.Json;
using static Sahmie.Core.ApplicationServices.Users.DomainServices.SSO.SSO;
//using static Sahmie.Core.ApplicationServices.Users.DomainServices.SSO.SSO;

namespace Sahmie.Core.ApplicationServices.Periods.DomainServices.PeriodDomainService
{
    public class PeriodDomainService : IPeriodDomainService
    {
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IPeriodQueryRepository _periodQueryRepository;
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateSarfaslHandler));
        private readonly IUserCommandRepository _userCommandRepository;
        private readonly IOrganQueryRepository _organQueryRepository;
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly IConfiguration _configuration;
        private readonly IGetUserGraph _getUserGraph;
        private readonly ITranslator translator;

        public PeriodDomainService(IPeriodCommandRepository commandRepository, IUserCommandRepository userCommandRepository, IOrganQueryRepository organQueryRepository, IUserQueryRepository userQueryRepository, IGetPeriodGraph getServiceGraph, IConfiguration configuration, IGetUserGraph getUserGraph, ITranslator translator, IPeriodQueryRepository periodQueryRepository)
        {
            _commandRepository = commandRepository;
            _userCommandRepository = userCommandRepository;
            _organQueryRepository = organQueryRepository;
            _userQueryRepository = userQueryRepository;
            _getServiceGraph = getServiceGraph;
            _configuration = configuration;
            _getUserGraph = getUserGraph;
            this.translator = translator;
            _periodQueryRepository = periodQueryRepository;
        }

        public async Task<DomainBusinessResult<Sarfasl>> CreateSarFasl(CreateSarfaslCommand command)
        {
            var res = new DomainBusinessResult<Sarfasl>();
            _logger.Information("CreateSarfaslCommand : {@request} ", command);

            #region Check Is Valid For Create;

            GetPeriodGraphInputModel getPeriodGraphInputModel = new()
            {
                Id = command.PeriodId,
                IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel() { Id = command.SubPeriodId }
            };

            var periodResult = await _getServiceGraph.GetGraph(model: getPeriodGraphInputModel);
            if (!periodResult.IsSuccess)
            {
                foreach (var error in periodResult.Errors)
                {
                    res.AddError(error.Message, error.Parameters);
                }
                return res;
            }
            var period = periodResult.Result;

            if (period == null)
            {
                res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Period]);
                return res;
            }

            var getUser_ssn = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { NationalCode = command.ManagerUser.NationalCode });
            //ArgumentNullException.ThrowIfNull(user);

            long userid = 0;

            if (getUser_ssn != null && getUser_ssn.Data.Count() > 0)
            {
                userid = getUser_ssn.Data.First().Id;
                if (getUser_ssn.Data.First().Id == command.ManagerUser.Id)
                {
                    GetUserGraphInputModel getUserGraphInputModel = new()
                    {
                        Id = command.ManagerUser.Id
                    };
                    var userResult = await _getUserGraph.GetGraph(model: getUserGraphInputModel);
                    var user = userResult.Result;
                    user.update(new Domain.Users.Parameters.UserUpdateParameter(command.ManagerUser.MobileNo, command.OrganId, 0));
                }
                else
                {
                    {
                        res.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.NationalCode);
                        return res;
                    }
                }
            }
            else
            {
                //var getUser_Id = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { Id = request.ManagerUser.Id });
                //getFromSSOByMobile
                SSO sso = new SSO(_configuration);
                var ssoUser = await sso.GetUserAsync(command.ManagerUser.MobileNo);
                if (Convert.ToBoolean(ssoUser.isError))
                {
                    res.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.MobileNo);
                    return res;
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
                    res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(command.ManagerUser.Id)]);
                    return res;
                }
                resClaims resClaims = JsonSerializer.Deserialize<resClaims>(resultClaims.errorMessage);


                var Checkfirstname = resClaims.claims.Single(s => s.claimType.ToLower() == "firstname").claimValue.Trim().Replace(" ", "").ToYekeArabic() == command.ManagerUser.FirstName.Trim().Replace(" ", "").ToYekeArabic();
                var Checklastname = resClaims.claims.Single(s => s.claimType.ToLower() == "lastname").claimValue.Trim().Replace(" ", "").ToYekeArabic() == command.ManagerUser.LastName.Trim().Replace(" ", "").ToYekeArabic();
                var Checknationalid = resClaims.claims.Single(s => s.claimType.ToLower() == "nationalid").claimValue == command.ManagerUser.NationalCode.Trim().Replace(" ", "");
                if (!Checkfirstname || !Checklastname || !Checknationalid)
                {
                    res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(command.ManagerUser.FirstName)]);
                    return res;
                }


                UserCreateParameter createUserParameter = new UserCreateParameter(command.ManagerUser.NationalCode, command.ManagerUser.FirstName, command.ManagerUser.LastName, command.ManagerUser.MobileNo, 0, 0, command.OrganId);
                DomainBusinessResult<User> resUser = User.Create(createUserParameter);

                if (!resUser.IsSuccess)
                {
                    res.AddError(translator[resUser.FirstError.Message], nameof(resUser.FirstError));
                    return res;
                }

                var organ = _organQueryRepository.GetOrganByIdAsync(command.OrganId).Result;

                if (organ.TypeOrganEngTitle == "HajoZiarat")//HajoZiarat
                {
                    resUser.Result.AssignRole(3);//RoleOperator
                }
                else
                {
                    resUser.Result.AssignRole(2);//RoleOrgan
                }


                _userCommandRepository.Insert(resUser.Result);
                _userCommandRepository.Commit();

                userid = resUser.Result.Id;

                //else
                //{
                //    AddMessage(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.NationalCode);
                //    return Result(0, ApplicationServiceStatus.ValidationError);
                //}

            }

            SarfaslCreateParameter createParameter = new SarfaslCreateParameter(SubPeriodId: command.SubPeriodId,
            Title: command.Title,
                                                                                OrganId: command.OrganId,
            IsActive: command.IsActive,
                                                                                SahmiehCount: command.SahmiehCount,
            managerUserId: userid,
                                                                                TypeRegistry: command.TypeRegistry,
                                                                                NotDispatchYears: command.NotDispatchYears,
                                                                                IsFollowParent: command.IsFollowParent,
                                                                                IsKarevanMandetory: command.IsKarevanMandetory);/*, request.KargroupId*/
            var sarfaslResult = period.AddSarfasl(createParameter);
            if (!sarfaslResult.IsSuccess)
            {
                foreach (var error in sarfaslResult.Errors)
                {
                    res.AddError(error.Message, error.Parameters);
                }
                return res;
            }

            if (sarfaslResult.Result == null)
            {
                res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sarfasl]);
                return res;
            }


            var sarfasl = sarfaslResult.Result;

            //OrganSarfaslCreateParameter createParameter = new OrganSarfaslCreateParameter(period.Id,
            //                                                                              request.SubPeriodId,
            //                                                                              sarfasl.OrganId,
            //                                                                              request.ProvinceId,
            //                                                                              request.SahmiehCount,
            //                                                                              userid,
            //                                                                              request.SarfaslId);/*request.PeriodId, request.SubPeriodId, request.OrganId*/

            //var organSarfasl = period.AddOrganSarfasl(createParameter);

            //Delete&InsertUserInRoleOrgan

            _logger.Information($"CreateSarfaslCommand : {createParameter} ");
            #endregion

            #region Commit
            await _userCommandRepository.CommitAsync();
            await _commandRepository.CommitAsync();
            #endregion





            return res;
        }

        public async Task<DomainBusinessResult<OrganSarfasl>> CreateOrganSarFasl(CreateOrganSarfaslCommand command)
        {
            var res = new DomainBusinessResult<OrganSarfasl>();
            _logger.Information("CreateOrganSarfaslCommand : {@request} ", command);


            var sarfasl_ = await _periodQueryRepository.GetSarfaslByIdAsync(command.SarfaslId);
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
                        Id = command.SarfaslId,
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
                    res.AddError(error.Message, error.Parameters);
                }
                return res;
            }
            var period = periodResult.Result;

            if (period == null)
            {
                res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Period]);
                return res;
            }
            if (period.SubPeriods == null || period.SubPeriods.Count() == 0)
            {
                res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganSarfasl]);
                return res;
            }

            var subPeriod = period.SubPeriods.Single(sp => sp.Id == subperiod_.Id /*request.SubPeriodId*/);
            if (subPeriod == null)
            {
                res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod]);
                return res;
            }

            if (subPeriod.Sarfasls == null || subPeriod.Sarfasls.Count() == 0)
            {
                res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganSarfasl]);
                return res;
            }

            var sarfasl = subPeriod.Sarfasls.Single(s => s.Id == command.SarfaslId);
            if (sarfasl == null)
            {
                res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sarfasl]);
                return res;
            }

            //var Organsargasl = sarfasl.OrganSarfasls.Single(o => o.ProvinceId == request.ProvinceId);
            //if(Organsargasl != null)
            //{
            //    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_IS_DUPLICATED, TranslatorKeys.OrganSarfasl]);
            //    return Result(0, ApplicationServiceStatus.ValidationError);
            //}

            var SumSahmiehCountORganSarfasl = sarfasl.OrganSarfasls.Sum(s => s.SahmiehCount);
            if (SumSahmiehCountORganSarfasl + command.SahmiehCount > sarfasl.SahmiehCount)
            {
                res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_SahmieCountSarfasl_IsOver]);
                return res;
            }



            var getUser_ssn = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { NationalCode = command.ManagerUser.NationalCode });
            //ArgumentNullException.ThrowIfNull(user);

            long userid = 0;

            if (getUser_ssn != null && getUser_ssn.Data.Count() > 0)
            {
                userid = getUser_ssn.Data.First().Id;
                if (getUser_ssn.Data.First().Id == command.ManagerUser.Id)
                {
                    GetUserGraphInputModel getUserGraphInputModel = new()
                    {
                        Id = command.ManagerUser.Id
                    };
                    var userResult = await _getUserGraph.GetGraph(model: getUserGraphInputModel);
                    var user = userResult.Result;
                    user.update(new Domain.Users.Parameters.UserUpdateParameter(command.ManagerUser.MobileNo, sarfasl_.OrganId, command.ProvinceId));
                }
                else
                {
                    {
                        res.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.NationalCode);
                        return res;
                    }
                }
            }
            else
            {
                //var getUser_Id = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { Id = request.ManagerUser.Id });
                //getFromSSOByMobile
                SSO sso = new SSO(_configuration);
                var ssoUser = await sso.GetUserAsync(command.ManagerUser.MobileNo);
                if (Convert.ToBoolean(ssoUser.isError))
                {
                    res.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.NationalCode);
                    return res;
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
                    res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(command.ManagerUser.Id)]);
                    return res;
                }
                resClaims resClaims = JsonSerializer.Deserialize<resClaims>(resultClaims.errorMessage);
                //string firstName = "", lastName = "", nationalId = "";
                var Checkfirstname = resClaims.claims.Single(s => s.claimType.ToLower() == "firstname").claimValue.Trim().Replace(" ", "").ToYekeArabic() == command.ManagerUser.FirstName.Trim().Replace(" ", "").ToYekeArabic();
                var Checklastname = resClaims.claims.Single(s => s.claimType.ToLower() == "lastname").claimValue.Trim().Replace(" ", "").ToYekeArabic() == command.ManagerUser.LastName.Trim().Replace(" ", "").ToYekeArabic();
                var Checknationalid = resClaims.claims.Single(s => s.claimType.ToLower() == "nationalid").claimValue == command.ManagerUser.NationalCode.Trim().Replace(" ", "");
                if (!Checkfirstname || !Checklastname || !Checknationalid)
                {
                    res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(command.ManagerUser.FirstName)]);
                    return res;
                }

                UserCreateParameter createUserParameter = new UserCreateParameter(command.ManagerUser.NationalCode, command.ManagerUser.FirstName, command.ManagerUser.LastName, command.ManagerUser.MobileNo, 0, command.ProvinceId, sarfasl_.OrganId);

                DomainBusinessResult<User> resUser = User.Create(createUserParameter);

                if (!resUser.IsSuccess)
                {
                    res.AddError(translator[resUser.FirstError.Message], nameof(resUser.FirstError));
                    return res;
                }

                resUser.Result.AssignRole(3);

                _userCommandRepository.Insert(resUser.Result);
                _userCommandRepository.Commit();

                userid = resUser.Result.Id;
            }

            OrganSarfaslCreateParameter createParameter = new OrganSarfaslCreateParameter(period.Id,
                                                                                          subPeriod.Id,
                                                                                          sarfasl.OrganId,
                                                                                          command.ProvinceId,
                                                                                          command.SahmiehCount,
                                                                                          userid,
                                                                                          command.SarfaslId);/*request.PeriodId, request.SubPeriodId, request.OrganId*/

            var organSarfasl = period.AddOrganSarfasl(createParameter);
            if (organSarfasl == null)
            {
                res.AddError(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.OrganSarfasl]);
                return res;
            }

            if (!organSarfasl.IsSuccess)
            {
                foreach (var error in organSarfasl.Errors)
                {
                    res.AddError(error.Message, error.Parameters);
                }
                return res;
            }

            _logger.Information($"CreateOrganSarfaslCommand : {createParameter} ");
            #endregion

            #region Commit
            await _commandRepository.CommitAsync();
            #endregion

            return res;
        }
    }
}
