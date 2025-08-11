using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Extentions;
using Maad.Utilities.Services.Localizations;
using Microsoft.Extensions.Configuration;
using Sahmie.Core.ApplicationServices.Users.DomainServices.SSO;
using Sahmie.Core.Contract.Organs.Queries;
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
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.UpdateSarfasl;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Serilog;
using System.Text.Json;
using static Sahmie.Core.ApplicationServices.Users.DomainServices.SSO.SSO;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Sarfasl.UpdateSarfasl
{
    public class UpdateSarfaslHandler : CommandHandler<UpdateSarfaslCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateSarfaslHandler));
        private readonly IPeriodQueryRepository _periodQueryRepository;
        private readonly ISahmieQueryRepository _sahmieQueryRepository;
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IUserCommandRepository _userCommandRepository;
        private readonly IOrganQueryRepository _organQueryRepository;
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IGetPeriodGraph _getServiceGraph;
        private readonly IConfiguration _configuration;
        private readonly IGetUserGraph _getUserGraph;
        private readonly ITranslator translator;

        public UpdateSarfaslHandler(MaadServices maadServices, IGetPeriodGraph getServiceGraph
            , IPeriodCommandRepository commandRepository, IPeriodQueryRepository periodQueryRepository
            , ITranslator translator, IUserCommandRepository userCommandRepository, IUserQueryRepository userQueryRepository, IGetUserGraph getUserGraph, IConfiguration configuration, IOrganQueryRepository organQueryRepository, ISahmieQueryRepository sahmieQueryRepository) : base(maadServices)
        {
            _getServiceGraph = getServiceGraph;
            _commandRepository = commandRepository;
            _periodQueryRepository = periodQueryRepository;
            this.translator = translator;
            _userCommandRepository = userCommandRepository;
            _userQueryRepository = userQueryRepository;
            _getUserGraph = getUserGraph;
            _configuration = configuration;
            _organQueryRepository = organQueryRepository;
            _sahmieQueryRepository = sahmieQueryRepository;
        }

        #endregion
        public override async Task<CommandResult> Handle(UpdateSarfaslCommand request)
        {
            _logger.Information("UpdateSarfaslCommand :   {@request}  ", request);

            var sahmies = _sahmieQueryRepository.GetSahmiesAsync(new RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies.GetSahmiesQuery() { SarfaslId = request.Id }).Result;

            if (sahmies.TotalCount > request.SahmiehCount)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.SarfaslSahmiehCount]);
                return Result(ApplicationServiceStatus.ValidationError);
            }

            var organ = _organQueryRepository.GetOrganByIdAsync(request.OrganId).Result;

            bool organIsHajoZiarat = organ.TypeOrganEngTitle == "HajoZiarat";

            var organSarfasls = await _periodQueryRepository.GetOrganSarfaslsAsync(new RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls.GetOrganSarfaslsQuery()
            { SarfaslId = request.Id });

            if (!organIsHajoZiarat && organSarfasls.Data.Count() > 0)
            {
                if (organSarfasls.Data.First().OrganId != request.OrganId)
                {
                    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_Sarfasl_Has_Organ]);
                    return Result(ApplicationServiceStatus.ValidationError);
                }

            }



            #region Get Period Graph
            GetPeriodGraphInputModel getPeriodGraphInputModel = new()
            {
                Id = request.PeriodId,
                IncludeSubPeriodsModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSubPeriodsModel
                {
                    Id = request.SubPeriodId,
                    IncludeSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeSarfaslModel
                    {
                        Id = request.Id,
                        IncludeOrganSarfaslModel = new Contract.Periods.DomainServices.GetPeriodGraph.Model.IncludeOrganSarfaslModel()
                        {
                            NeedAll = organIsHajoZiarat ? false : true,
                            SarfaslId = organIsHajoZiarat ? request.Id : null,
                            ProvinceId = organIsHajoZiarat ? organ.ProvinceId : null,
                            OrganId = organIsHajoZiarat ? organ.Id : null
                        }
                    }
                },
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

            if (period == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Period]);
                return Result(ApplicationServiceStatus.ValidationError);
            }

            var sarfasl = period.SubPeriods.First().Sarfasls.First();
            if (organIsHajoZiarat && sarfasl.OrganId != request.OrganId && sahmies.Data.Count() > 0)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_Sahmie_FOUND]);
                return Result(ApplicationServiceStatus.ValidationError);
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
                    user.update(new Domain.Users.Parameters.UserUpdateParameter(request.ManagerUser.MobileNo, request.OrganId, organ.ProvinceId));

                    if (organ.TypeOrganEngTitle != "HajoZiarat")
                    {
                        user.AssignRole(2);
                    }
                    else
                    {
                        user.AssignRole(3);
                    }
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

                UserCreateParameter createUserParameter = new UserCreateParameter(request.ManagerUser.NationalCode, request.ManagerUser.FirstName, request.ManagerUser.LastName, request.ManagerUser.MobileNo, 0, 0, 0);

                DomainBusinessResult<User> res = User.Create(createUserParameter);

                if (!res.IsSuccess)
                {
                    AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                    return Result(ApplicationServiceStatus.ValidationError);
                }

                if (organ.TypeOrganEngTitle != "HajoZiarat")
                {
                    res.Result.AssignRole(2);
                }
                else
                {
                    res.Result.AssignRole(3);
                }

                _userCommandRepository.Insert(res.Result);
                _userCommandRepository.Commit();

                userid = res.Result.Id;

                //else
                //{
                //    AddMessage(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.NationalCode);
                //    return Result(ApplicationServiceStatus.ValidationError);
                //}

            }

            SarfaslUpdateParameter updateParameter = new SarfaslUpdateParameter(request.Id, request.SubPeriodId, request.Title, request.OrganId, request.IsActive, request.SahmiehCount, userid, request.TypeRegistry, request.NotDispatchYears/*, request.KargroupId*/, request.IsFollowParent, request.IsKarevanMandetory);

            if (organ.TypeOrganEngTitle == "HajoZiarat")//HajoZiarat
            {
                var organSarfasl = period.SubPeriods.Where(sp => sp.Id == request.SubPeriodId).Select(p => p.Sarfasls.Where(s => s.Id == request.Id).Select(s => s.OrganSarfasls.Where(os => os.OrganId == organ.Id && os.ProvinceId == organ.ProvinceId).FirstOrDefault()).FirstOrDefault()).FirstOrDefault();
                var resUpdateOrganSarfasl = period.UpdateOrganSarfasl(new OrganSarfaslUpdateParameter(organSarfasl.Id, request.PeriodId, request.SubPeriodId, request.OrganId, request.SahmiehCount, userid, request.Id));
                if (!resUpdateOrganSarfasl.IsSuccess)
                {
                    AddMessage(translator[resUpdateOrganSarfasl.FirstError.Message], nameof(resUpdateOrganSarfasl.FirstError));
                    return Result(ApplicationServiceStatus.ValidationError);
                }
            }

            var resUpdateSarfasl = period.updateSarfasl(updateParameter);
            if (!resUpdateSarfasl.IsSuccess)
            {
                AddMessage(translator[resUpdateSarfasl.FirstError.Message], nameof(resUpdateSarfasl.FirstError));
                return Result(ApplicationServiceStatus.ValidationError);
            }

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
