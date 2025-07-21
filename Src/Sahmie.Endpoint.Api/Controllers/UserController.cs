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

namespace Sahmie.Endpoint.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseController
    {
        private readonly ILogger<UserController> _logger;
        private readonly IConfiguration _configuration;
        public UserController(ILogger<UserController> logger,
            IConfiguration configuration)
        {

            _logger = logger;
            _configuration = configuration;
        } 

        #region Queries

        #region GetToken

        [RoleRequirement("ManagementPanel, setad")]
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



            Claim nati = new Claim("nationalcode", login.NationalCode);

            var ssoClaim = new List<Claim>();
            foreach (var claim in claims.Claims)
            {
                ssoClaim.Add(claim);
            }
            ssoClaim.Add(nati);
            var jwtToken = TokenService.Generate(claims.Id == null ? claims.Claims.SingleOrDefault(x => x.Type == "sub").Value : claims.Id, ssoClaim, _configuration);


            var tokenRoles = claims.Claims.Where(claim => claim.Type.Equals("role")).Select(x => x.Value.Trim().ToLower()).ToList();

            if (!claims.Claims.Any(claim => claim.Type.Equals("role")))
            {

                return Unauthorized();

            }


            var Result = new LoginResult
            {
                tokenMangement = token,
                tokenBasic = jwtToken

            };
            return new ObjectResult(Result);
        }

        #endregion

        #region GetUsers

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers([FromQuery] GetUsersQuery query)
           => await Query<GetUsersQuery, DataResult<List<GetUsersResponse>>>(query);

        #endregion

        #endregion
    }
}
