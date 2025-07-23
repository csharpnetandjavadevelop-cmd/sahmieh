using Maad.Core.ApplicationServices.Common;
using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Microsoft.Extensions.Configuration;
using Sahmie.Core.ApplicationServices.Users.DomainServices.SSO;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUser;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using System.Text.Json;
using static Sahmie.Core.ApplicationServices.Users.DomainServices.SSO.SSO;

namespace Sahmie.Core.ApplicationServices.Users.Queries.Users.GetUser;

public class GetUserHandler : QueryHandler<GetUserQuery, GetUserResponse>
{
    private readonly IUserQueryRepository _queryRepository;
    private readonly IConfiguration _configuration;

    public GetUserHandler(MaadServices maadServices, IUserQueryRepository queryRepository, IConfiguration configuration)
        : base(maadServices)
    {
        _queryRepository = queryRepository;
        _configuration = configuration;
    }

    public override async Task<QueryResult<GetUserResponse>> Handle(GetUserQuery request)
    {
        var list = await _queryRepository.GetUsersAsync(new GetUsersQuery() { Mobile = request.Mobile });

        if (list.Data.Count == 0)
        {
            SSO sso = new SSO(_configuration);
            var ssoUser = await sso.GetUserAsync(request.Mobile);
            if (Convert.ToBoolean(ssoUser.isError))
            {
                return Result(null, Maad.Core.ApplicationServices.Common.ApplicationServiceStatus.NotFound);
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
                //AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_REQUEST, nameof(request.ManagerUser.Id)]);
                return Result(null, ApplicationServiceStatus.ValidationError);
            }
            resClaims resClaims = JsonSerializer.Deserialize<resClaims>(resultClaims.errorMessage);
            //string firstName = "", lastName = "", nationalId = "";
            foreach (var claim in resClaims.claims)
            {
                switch (claim.claimType.ToLower())
                {
                    case "firstname":
                        user.FirstName = claim.claimValue;
                        continue;
                    case "lastname":
                        user.LastName = claim.claimValue;
                        continue;
                    case "nationalid":
                        user.nationalCode = claim.claimValue;
                        continue;
                    default:
                        break;
                }
            }
            GetUserResponse retUser_ = new GetUserResponse()
            { FirstName = user.FirstName, LastName = user.LastName, Id = 0, ManegmentPanelUserId = 0, MobileNo = request.Mobile, NationalCode = user.nationalCode, OrganId = 0, ProvinceId = 0 };
            return Result(retUser_);
        }

        GetUserResponse retUser = new GetUserResponse()
        { FirstName = list.Data.First().FirstName, LastName = list.Data.First().LastName, Id = list.Data.First().Id, ManegmentPanelUserId = list.Data.First().ManegmentPanelUserId, MobileNo = request.Mobile, NationalCode = list.Data.First().NationalCode, OrganId = list.Data.First().OrganId, ProvinceId = list.Data.First().ProvinceId };

        return Result(retUser);
    }
}
