using Maad.Core.ApplicationServices.Queries;
using Maad.EndPoints.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.DeleteSahmie;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.UpdateSahmie;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;
using Sahmie.Endpoint.Api.Attributes;
using Sahmie.Shared.Services;
using System.Security.Claims;

namespace Sahmie.Endpoint.Api.Controllers
{
    //[TokenRequirement]
    [Route("api/[controller]")]
    public class SahmieController : BaseController
    {
        private readonly IConfiguration _configuration;

        public SahmieController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        #region SahmiehCertificate
        #region Commands

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPost("CreateSahmie")]
        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        public async Task<IActionResult> CreateSahmie([FromBody] CreateSahmieWithNoClaimsCommand request)
        {
            var token = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrWhiteSpace(token))
                return Unauthorized();

            if (string.IsNullOrEmpty(Request.Headers["Authorization"]))
                return Unauthorized();
            ClaimsPrincipal principal = new ClaimsPrincipal();
            var claims = TokenService.IsValidTokenExternal("JwtSettings", token, HttpContext, _configuration, out principal);
            if (claims is null)
            {

                return Unauthorized();
            }

            string organId = "0";
            try
            {
                organId = claims.Claims.Where(c => c.Type.ToLower() == "organid").First().Value;
            }
            catch (Exception)
            {

            }

            string provinceId = "0";
            try
            {
                provinceId = claims.Claims.Where(c => c.Type.ToLower() == "provinceid").First().Value;
            }
            catch (Exception)
            {

            }

            return await Create<CreateSahmieCommand, long>(new CreateSahmieCommand()
            {
                Address = request.Address,
                BirthDate = request.BirthDate,
                CityBirthPlaceId = request.CityBirthPlaceId,
                CityDispatchId = request.CityDispatchId,
                FatherName = request.FatherName,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Iban = request.Iban,
                IsRegisteredInKarevan = request.IsRegisteredInKarevan,
                KargroupId = request.KargroupId,
                Mobile = request.Mobile,
                NationalCode = request.NationalCode,
                OrganId = long.Parse(organId),
                ProvinceId = long.Parse(provinceId),
                PostalCode = request.PostalCode,
                SanadNumber = request.SanadNumber,
                SarfaslId = request.SarfaslId
            });
        }

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdateSahmie")]
        public async Task<IActionResult> UpdateSahmie([FromBody] UpdateSahmieWithNoClaimsCommand request)
        {
            var token = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrWhiteSpace(token))
                return Unauthorized();

            if (string.IsNullOrEmpty(Request.Headers["Authorization"]))
                return Unauthorized();
            ClaimsPrincipal principal = new ClaimsPrincipal();
            var claims = TokenService.IsValidTokenExternal("JwtSettings", token, HttpContext, _configuration, out principal);
            if (claims is null)
            {

                return Unauthorized();
            }

            string organId = "0";
            try
            {
                organId = claims.Claims.Where(c => c.Type.ToLower() == "organid").First().Value;
            }
            catch (Exception)
            {

            }

            string provinceId = "0";
            try
            {
                provinceId = claims.Claims.Where(c => c.Type.ToLower() == "provinceid").First().Value;
            }
            catch (Exception)
            {

            }

            return await Edit(new UpdateSahmieCommand()
            {
                Address = request.Address,
                BirthDate = request.BirthDate,
                CityBirthPlaceId = request.CityBirthPlaceId,
                CityDispatchId = request.CityDispatchId,
                FatherName = request.FatherName,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Iban = request.Iban,
                IsRegisteredInKarevan = request.IsRegisteredInKarevan,
                KargroupId = request.KargroupId,
                Mobile = request.Mobile,
                NationalCode = request.NationalCode,
                OrganId = long.Parse(organId),
                ProvinceId = long.Parse(provinceId),
                PostalCode = request.PostalCode,
                SanadNumber = request.SanadNumber,
                SarfaslId = request.SarfaslId
            });
        }

        [RoleRequirement("ManagementPanel, setad")]
        [HttpDelete("DeleteSahmie")]
        public async Task<IActionResult> DeleteSahmie([FromQuery] DeleteSahmieCommand request)
          => await Delete(request);
        #endregion

        #region Queries

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSahmieById")]
        public async Task<IActionResult> GetSahmieById([FromQuery] GetSahmieByIdQuery query)
            => await Query<GetSahmieByIdQuery, GetSahmieByIdResponse>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSahmies")]
        public async Task<IActionResult> GetSahmies([FromQuery] GetSahmiesQuery query)
            => await Query<GetSahmiesQuery, DataResult<List<GetSahmiesResponse>>>(query);

        #endregion

        #endregion
    }
}
