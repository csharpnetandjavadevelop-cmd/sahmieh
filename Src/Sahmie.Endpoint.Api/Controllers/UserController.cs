using Maad.EndPoints.Web.Controllers;
using Maad.Utilities.Extentions;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Sahmie.Endpoint.Api.Models.User;
using Sahmie.Shared.Services;
using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Sahmie.Endpoint.Api.Attributes;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUser;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetSabteAhval;

namespace Sahmie.Endpoint.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseController
    {
        private readonly ILogger<UserController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IUserQueryRepository _userQueryRepository;
        public UserController(ILogger<UserController> logger,
            IConfiguration configuration,
            IUserQueryRepository userQueryRepository)
        {

            _logger = logger;
            _configuration = configuration;
            _userQueryRepository = userQueryRepository;
        }

        #region Queries

        #region GetToken

        //[RoleRequirement("Admin")]
        [HttpPost("Token")]
        public IActionResult Token([FromBody] LoginModel login)
        {
            var token = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrWhiteSpace(token))
                return Unauthorized();
            if (login.NationalCode == null)
                return Unauthorized();

            if (!login.NationalCode.IsNationalCode())
            {
                return Unauthorized();
            }

            if (string.IsNullOrEmpty(Request.Headers["Authorization"]))
                return Unauthorized();
            ClaimsPrincipal principal = new ClaimsPrincipal();
            var claims = TokenService.IsValidTokenExternal("JwtSettings", token, HttpContext, _configuration, out principal);
            if (claims is null)
            {

                return Unauthorized();
            }

            string natioalId = "";

            Claim nati = new Claim("nationalcode", login.NationalCode);

            var ssoClaim = new List<Claim>();
            foreach (var claim in claims.Claims)
            {
                if (claim.Type.ToLower() == "nationalid")
                {
                    natioalId = claim.Value;
                }
                ssoClaim.Add(claim);
            }
            ssoClaim.Add(nati);

            var jwtToken = TokenService.GenerateJWT(claims.Id == null ? claims.Claims.SingleOrDefault(x => x.Type == "sub").Value : claims.Id, ssoClaim, _configuration);

            if (natioalId != "")
            {
                var user = _userQueryRepository.GetUsersAsync(new GetUsersQuery() { NationalCode = natioalId }).Result;

                var userRoles = _userQueryRepository.GetUsersInRolesAsync(natioalId).Result;

                string adminAllows = "GetOrgans,GetTypesOrgans,GetPeriods,GetSarfasls,GetUsers,GetExceptions,ReportSahmies";
                string organAllows = "GetOrganSarfasls,ReportSahmies";
                string operatorAllows = "GetSahmies";

                foreach (var role in userRoles)
                {

                    switch (role.RoleTitle.ToLower())
                    {
                        case "admin":
                            var adminAllowClaim = new Claim("Allows", adminAllows);
                            ssoClaim.Add(adminAllowClaim);
                            break;
                        case "organ":
                            var organAllowsClaim = new Claim("Allows", organAllows);
                            ssoClaim.Add(organAllowsClaim);
                            break;
                        case "operator":
                            var operatorAllowsClaim = new Claim("Allows", operatorAllows);
                            ssoClaim.Add(operatorAllowsClaim);
                            break;

                        default:
                            break;
                    }
                    var claim = new Claim("role", role.RoleTitle);
                    ssoClaim.Add(claim);
                }

                //var tokenProvinces = claims.Claims.Where(claim => claim.Type.ToLower().Equals("provinceid")).Select(x => x.Value.Trim().ToLower()).ToList();

                if (user.Data.Count() > 0)
                {
                    //if (tokenProvinces.Count() > 0)
                    //{
                    //    var claimToRemove = claims.Claims.Where(claim => claim.Type.ToLower().Equals("provinceid")).First();
                    //    ssoClaim.Remove(claimToRemove);
                    //}
                    var userclaims = new[]
           {
                    new Claim("OrganId", user.Data.First().OrganId.ToString()),
                    new Claim("ProvinceIdSahmie", user.Data.First().ProvinceId.ToString()),
                    new Claim("UserIdSahmie", userRoles.Any(r=>r.RoleTitle.ToLower()=="admin") ? "0" : user.Data.First().Id.ToString()),

                };
                    ssoClaim.AddRange(userclaims);
                }
                else
                {
                    var newclaims = new[]
           {
                    new Claim("OrganId", "0"),
                    new Claim("ProvinceIdSahmie", "0"),

                };
                    ssoClaim.AddRange(newclaims);
                }
            }

            var newToken = TokenService.GenerateJWTSettings(claims.Id == null ? claims.Claims.SingleOrDefault(x => x.Type == "sub").Value : claims.Id, ssoClaim, _configuration);


            var tokenRoles = claims.Claims.Where(claim => claim.Type.Equals("role")).Select(x => x.Value.Trim().ToLower()).ToList();

            if (!ssoClaim.Any(claim => claim.Type.Equals("role")))
            {

                return Unauthorized();

            }


            var Result = new LoginResult
            {
                tokenMangement = newToken,
                tokenBasic = jwtToken

            };
            return new ObjectResult(Result);
        }

        #endregion

        #region GetUsers

        [RoleRequirement("Admin")]
        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers([FromQuery] GetUsersQuery query)
           => await Query<GetUsersQuery, DataResult<List<GetUsersResponse>>>(query);

        #endregion

        #region GetUser

        [RoleRequirement("Admin, Organ")]
        [HttpGet("GetUser")]
        public async Task<IActionResult> GetUser([FromQuery] GetUserQuery query)
           => await Query<GetUserQuery, GetUserResponse>(query);

        #endregion

        #endregion
    }
}
