using Maad.Core.ApplicationServices.Queries;
using Maad.EndPoints.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.DeleteSahmie;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.UpdateSahmie;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetAllKarevanOmreh;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieBankStatus;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmiesForExcel;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.ReportSahmies;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetSabteAhval;
using Sahmie.Endpoint.Api.Attributes;
using Sahmie.Infra.Sql.Query.Provinces.Entities;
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

        [RoleRequirement("Operator")]
        [HttpPost("CreateSahmie")]
        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        public async Task<IActionResult> CreateSahmie([FromBody] CreateSahmieCommand request)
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
                provinceId = claims.Claims.Where(c => c.Type.ToLower() == "provinceidsahmie").First().Value;
            }
            catch (Exception)
            {

            }


            request.OrganId = long.Parse(organId);
            request.ProvinceId = long.Parse(provinceId);

            return await Create<CreateSahmieCommand, long>(request);
        }

        [RoleRequirement("Operator")]
        [HttpPut("UpdateSahmie")]
        public async Task<IActionResult> UpdateSahmie([FromBody] UpdateSahmieCommand request)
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
                provinceId = claims.Claims.Where(c => c.Type.ToLower() == "provinceidsahmie").First().Value;
            }
            catch (Exception)
            {

            }

            request.OrganId = long.Parse(organId);
            request.ProvinceId = long.Parse(provinceId);
            return await Edit(request);
        }

        [RoleRequirement("Operator")]
        [HttpDelete("DeleteSahmie")]
        public async Task<IActionResult> DeleteSahmie([FromQuery] DeleteSahmieCommand request)
          => await Delete(request);
        #endregion

        #region Queries

        [RoleRequirement("Operator")]
        [HttpGet("GetSahmieById")]
        public async Task<IActionResult> GetSahmieById([FromQuery] GetSahmieByIdQuery query)
            => await Query<GetSahmieByIdQuery, GetSahmieByIdResponse>(query);

        [RoleRequirement("Operator")]
        [HttpGet("GetSahmieBankStatus")]
        public async Task<IActionResult> GetSahmieBankStatus([FromQuery] GetSahmieBankStatusQuery query)
            => await Query<GetSahmieBankStatusQuery, DomainBusinessResult<GetSahmieBankStatusResponse>>(query);

        [RoleRequirement("Operator")]
        [HttpGet("GetSahmies")]
        public async Task<IActionResult> GetSahmies([FromQuery] GetSahmiesQuery query)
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
                provinceId = claims.Claims.Where(c => c.Type.ToLower() == "provinceidsahmie").First().Value;
            }
            catch (Exception)
            {

            }
            query.ProvinceId = long.Parse(provinceId);
            query.OrganId = long.Parse(organId);
            return await Query<GetSahmiesQuery, DataResult<List<GetSahmiesResponse>>>(query);
        }

        [RoleRequirement("Admin, Organ")]
        [HttpGet("ReportSahmies")]
        public async Task<IActionResult> ReportSahmies([FromQuery] ReportSahmiesQuery query)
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
            query.OrganId = long.Parse(organId);
            return await Query<ReportSahmiesQuery, DataResult<List<ReportSahmiesResponse>>>(query);
        }

        [RoleRequirement("Admin, Organ")]
        [HttpGet("GetSahmiesForExcel")]
        public async Task<IActionResult> GetSahmiesForExcel([FromQuery] GetSahmiesForExcelQuery query)
            => await Query<GetSahmiesForExcelQuery, DataResult<List<GetSahmiesForExcelResponse>>>(query);

        #region GetSabteAhval

        [RoleRequirement("Operator, Admin")]
        [HttpGet("GetSabteAhval")]
        public async Task<IActionResult> GetSabteAhval([FromQuery] GetSabteAhvalQuery query)
           => await Query<GetSabteAhvalQuery, GetSabteAhvalResponse>(query);

        #endregion

        #region GetAllKarevanOmreh

        [RoleRequirement("Operator")]
        [HttpGet("GetAllKarevanOmreh")]
        public async Task<IActionResult> GetAllKarevanOmreh([FromQuery] GetAllKarevanOmrehQuery query)
           => await Query<GetAllKarevanOmrehQuery, List<GetAllKarevanValueLabel>>(query);

        #endregion
        #endregion

        #endregion
    }
}
