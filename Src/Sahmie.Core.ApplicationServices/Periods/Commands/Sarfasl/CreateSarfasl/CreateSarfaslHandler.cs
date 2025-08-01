using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Extentions;
using Maad.Utilities.Services.Localizations;
using Microsoft.Extensions.Configuration;
using Sahmie.Core.ApplicationServices.Users.DomainServices.SSO;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Users.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Serilog;
using System.Security.Claims;
using System.Text.Json;
using static Sahmie.Core.ApplicationServices.Users.DomainServices.SSO.SSO;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Sarfasl.CreateSarfasl
{
    public class CreateSarfaslHandler : CommandHandler<CreateSarfaslCommand, long>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateSarfaslHandler));
        private readonly IUserCommandRepository _userCommandRepository;
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly IConfiguration _configuration;
        private readonly IGetUserGraph _getUserGraph;
        private readonly ITranslator translator;

        public CreateSarfaslHandler(MaadServices maadServices
                        , IPeriodCommandRepository commandRepository
                        , IGetPeriodGraph getServiceGraph,
ITranslator translator,
IUserQueryRepository userQueryRepository,
IGetUserGraph getUserGraph,
IUserCommandRepository userCommandRepository,
IConfiguration configuration) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _getServiceGraph = getServiceGraph;
            this.translator = translator;
            _userQueryRepository = userQueryRepository;
            _getUserGraph = getUserGraph;
            _userCommandRepository = userCommandRepository;
            _configuration = configuration;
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
                    user.update(new Domain.Users.Parameters.UserUpdateParameter(request.ManagerUser.MobileNo, request.OrganId, 0));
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
                    //name = res.users.FirstOrDefault()
                    //family = "موذن",
                    //father = "بابا",
                    //nationalCode = res.users.FirstOrDefault().
                };

                var resultClaims = await sso.GetUserClaimsAsync(user.id);
                if (Convert.ToBoolean(resultClaims.isError))
                {
                    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.Id)]);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }
                resClaims resClaims = JsonSerializer.Deserialize<resClaims>(resultClaims.errorMessage);


                var Checkfirstname = resClaims.claims.Single(s => s.claimType.ToLower() == "firstname").claimValue.Trim().Replace(" ", "").ToYekeArabic() == request.ManagerUser.FirstName.Trim().Replace(" ", "").ToYekeArabic();
                var Checklastname = resClaims.claims.Single(s => s.claimType.ToLower() == "lastname").claimValue.Trim().Replace(" ", "").ToYekeArabic() == request.ManagerUser.LastName.Trim().Replace(" ", "").ToYekeArabic();
                var Checknationalid = resClaims.claims.Single(s => s.claimType.ToLower() == "nationalid").claimValue == request.ManagerUser.NationalCode.Trim().Replace(" ", "");
                if (!Checkfirstname || !Checklastname  || !Checknationalid )
                {
                    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.FirstName)]);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }

                //string firstName = "", lastName = "", nationalId = "";
                //foreach (var claim in resClaims.claims)
                //{
                //    switch (claim.claimType.ToLower())
                //    {
                //        case "firstname":
                //            if (request.ManagerUser.FirstName.Trim().Replace(" ", "").ToYekeArabic() != claim.claimValue.ToYekeArabic())
                //            {
                //                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.FirstName)]);
                //                return Result(0, ApplicationServiceStatus.ValidationError);
                //            }
                //            continue;
                //        case "lastname":
                //            if (request.ManagerUser.LastName.Trim().Replace(" ", "").ToYekeArabic() != claim.claimValue.ToYekeArabic())
                //            {
                //                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.LastName)]);
                //                return Result(0, ApplicationServiceStatus.ValidationError);
                //            }
                //            continue;
                //        case "nationalid":
                //            if (request.ManagerUser.NationalCode.Trim().Replace(" ", "").ToYekeArabic() != claim.claimValue.ToYekeArabic())
                //            {
                //                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.NationalCode)]);
                //                return Result(0, ApplicationServiceStatus.ValidationError);
                //            }
                //            continue;
                //        default:
                //            break;
                //    }
                //}


                UserCreateParameter createUserParameter = new UserCreateParameter(request.ManagerUser.NationalCode, request.ManagerUser.FirstName, request.ManagerUser.LastName, request.ManagerUser.MobileNo, 0, 0, request.OrganId);

                DomainBusinessResult<User> res = User.Create(createUserParameter);

                if (!res.IsSuccess)
                {
                    AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }

                res.Result.AssignRole(2);

                _userCommandRepository.Insert(res.Result);
                _userCommandRepository.Commit();

                userid = res.Result.Id;

                //else
                //{
                //    AddMessage(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.NationalCode);
                //    return Result(0, ApplicationServiceStatus.ValidationError);
                //}

            }

            SarfaslCreateParameter createParameter = new SarfaslCreateParameter(SubPeriodId: request.SubPeriodId,
                                                                                Title: request.Title,
                                                                                OrganId: request.OrganId,
                                                                                IsActive: request.IsActive,
                                                                                SahmiehCount: request.SahmiehCount,
                                                                                managerUserId: userid,
                                                                                TypeRegistry: request.TypeRegistry,
                                                                                NotDispatchYears: request.NotDispatchYears,
                                                                                IsFollowParent: request.IsFollowParent,
                                                                                IsKarevanMandetory: request.IsKarevanMandetory);/*, request.KargroupId*/
            var sarfaslResult = period.AddSarfasl(createParameter);
            if (!sarfaslResult.IsSuccess)
            {
                foreach (var error in sarfaslResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            if (sarfaslResult.Result == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sarfasl]);
                return Result(0, ApplicationServiceStatus.ValidationError);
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





            return Ok(sarfasl.Id);
        }
    }
}
