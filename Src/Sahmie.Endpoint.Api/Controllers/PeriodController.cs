
using Maad.Core.ApplicationServices.Queries;
using Maad.EndPoints.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.DeleteOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.UpdateOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.CreatePeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.DeletePeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.UpdatePeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.DeleteSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.UpdateSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.CreateSubPeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.DeleteSubPeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.UpdateSubPeriod;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriods;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodsDropDown;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfasls;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsByOrganIdDropDown;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsForExcel;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsByPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsDropDown;
using Sahmie.Endpoint.Api.Attributes;
using Sahmie.Shared.Services;
using System.Security.Claims;

namespace Sahmie.Endpoint.Api.Controllers
{
    //[TokenRequirement]
    [Route("api/[controller]")]
    public class PeriodController : BaseController
    {
        private readonly IConfiguration _configuration;

        public PeriodController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        #region Period
        #region Commands

        [RoleRequirement("Admin")]
        [HttpPost("CreatePeriod")]
        //[RoleRequirement("Operator, Manager, Supervisor, Security")] 
        public async Task<IActionResult> CreatePeriod([FromBody] CreatePeriodCommand request)
    => await Create<CreatePeriodCommand, long>(request);

        [RoleRequirement("Admin")]
        [HttpPut("UpdatePeriod")]
        public async Task<IActionResult> UpdatePeriod([FromBody] UpdatePeriodCommand request)
          => await Edit(request);

        [RoleRequirement("Admin")]
        [HttpDelete("Deleteperiod")]
        public async Task<IActionResult> Deleteperiod([FromBody] DeletePeriodCommand request)
          => await Delete(request);
        #endregion 

        #region Queries

        [RoleRequirement("Admin")]
        [HttpGet("GetPeriods")]
        public async Task<IActionResult> GetPeriods([FromQuery] GetPeriodsQuery query)
            => await Query<GetPeriodsQuery, DataResult<List<GetPeriodsResponse>>>(query);

        [RoleRequirement("Admin")]
        [HttpGet("GetPeriodsDropDown")]
        public async Task<IActionResult> GetPeriodsDropDown([FromQuery] GetPeriodsDropDownQuery query)
           => await Query<GetPeriodsDropDownQuery, List<GetPeriodsDropDownResponse>>(query);

        [RoleRequirement("Admin")]
        [HttpGet("GetPeriodById")]
        public async Task<IActionResult> GetPeriodById([FromQuery] GetPeriodByIdQuery query)
            => await Query<GetPeriodByIdQuery, GetPeriodByIdResponse>(query);
        #endregion

        #endregion

        #region SubPeriod
        #region Commands

        [RoleRequirement("Admin")]
        [HttpPost("CreateSubPeriod")]
        public async Task<IActionResult> CreateSubPeriod([FromBody] CreateSubPeriodCommand request)
    => await Create<CreateSubPeriodCommand, long>(request);

        [RoleRequirement("Admin")]
        [HttpPut("UpdateSubPeriod")]
        public async Task<IActionResult> UpdateSubPeriod([FromBody] UpdateSubPeriodCommand request)
          => await Edit(request);

        [RoleRequirement("Admin")]
        [HttpDelete("DeleteSubPeriod")]
        public async Task<IActionResult> DeleteSubPeriod([FromBody] DeleteSubPeriodCommand request)
          => await Delete(request);
        #endregion 

        #region Queries

        [RoleRequirement("Admin")]
        [HttpGet("GetSubPeriodById")]
        public async Task<IActionResult> GetSubPeriodById([FromQuery] GetSubPeriodByIdQuery query)
            => await Query<GetSubPeriodByIdQuery, GetSubPeriodByIdResponse>(query);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpGet("GetSubPeriodByTitle")]
        //public async Task<IActionResult> GetSubPeriodByTitle([FromQuery] GetSubPeriodByTitleQuery query)
        //   => await Query<GetSubPeriodByTitleQuery, GetSubPeriodByTitleResponse>(query);

        [RoleRequirement("Admin")]
        [HttpGet("GetSubPeriodsByPeriodId")]
        public async Task<IActionResult> GetSubPeriodsByPeriodId([FromQuery] GetSubPeriodsByPeriodIdQuery query)
            => await Query<GetSubPeriodsByPeriodIdQuery, List<GetSubPeriodsByPeriodIdResponse>>(query);

        [RoleRequirement("Admin")]
        [HttpGet("GetSubPeriodsDropDown")]
        public async Task<IActionResult> GetSubPeriodsDropDown([FromQuery] GetSubPeriodsDropDownQuery query)
            => await Query<GetSubPeriodsDropDownQuery, List<GetSubPeriodsDropDownResponse>>(query);

        #endregion

        #endregion

        #region Sarfasl
        #region Commands

        [RoleRequirement("Admin")]
        [HttpPost("CreateSarfasl")]
        public async Task<IActionResult> CreateSarfasl([FromBody] CreateSarfaslCommand request)
    => await Create<CreateSarfaslCommand, long>(request);

        [RoleRequirement("Admin")]
        [HttpPut("UpdateSarfasl")]
        public async Task<IActionResult> UpdateSarfasl([FromBody] UpdateSarfaslCommand request)
          => await Edit(request);

        [RoleRequirement("Admin")]
        [HttpDelete("DeleteSarfasl")]
        public async Task<IActionResult> DeleteSarfasl([FromBody] DeleteSarfaslCommand request)
          => await Delete(request);
        #endregion

        #region Queries

        [RoleRequirement("Admin, Operator")]
        [HttpGet("GetSarfaslById")]
        public async Task<IActionResult> GetSarfaslById([FromQuery] GetSarfaslByIdQuery query)
            => await Query<GetSarfaslByIdQuery, GetSarfaslByIdResponse>(query);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpGet("GetSarfaslByTitle")]
        //public async Task<IActionResult> GetSarfaslByTitle([FromQuery] GetSarfaslByTitleQuery query)
        //   => await Query<GetSarfaslByTitleQuery, GetSarfaslByTitleResponse>(query);

        [RoleRequirement("Admin")]
        [HttpGet("GetSarfaslsBySubPeriodId")]
        public async Task<IActionResult> GetSarfaslsBySubPeriodId([FromQuery] GetSarfaslsBySubPeriodIdQuery query)
            => await Query<GetSarfaslsBySubPeriodIdQuery, List<GetSarfaslsBySubPeriodIdResponse>>(query);

        [RoleRequirement("Admin")]
        [HttpGet("GetSarfasls")]
        public async Task<IActionResult> GetSarfasls([FromQuery] GetSarfaslsQuery query)
            => await Query<GetSarfaslsQuery, DataResult<List<GetSarfaslsResponse>>>(query);
        
        [RoleRequirement("Admin")]
        [HttpGet("GetSarfaslsForExcel")]
        public async Task<IActionResult> GetSarfaslsForExcel([FromQuery] GetSarfaslsForExcelQuery query)
            => await Query<GetSarfaslsForExcelQuery, DataResult<List<GetSarfaslsForExcelResponse>>>(query);

        [RoleRequirement("Admin, Organ, Operator")]
        [HttpGet("GetSarfaslsByOrganIdDropDown")]
        public async Task<IActionResult> GetSarfaslsByOrganIdDropDown()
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

            string userId = "0";
            try
            {
                userId = claims.Claims.Where(c => c.Type.ToLower() == "useridsahmie").First().Value;
            }
            catch (Exception)
            {

            }

            string role = "";
            try
            {
                role = claims.Claims.Where(c => c.Type.ToLower() == "role").First().Value;
            }
            catch (Exception)
            {

            }



            return await Query<GetSarfaslsByOrganIdDropDownQuery, List<GetSarfaslsByOrganIdDropDownResponse>>(new GetSarfaslsByOrganIdDropDownQuery() { OrganId = long.Parse(organId), ProvinceId = long.Parse(provinceId), UserId = long.Parse(userId), Role = role });
        }

        #endregion

        #endregion

        #region OrganSarfasl
        #region Commands

        [RoleRequirement("Organ")]
        [HttpPost("CreateOrganSarfasl")]
        public async Task<IActionResult> CreateOrganSarfasl([FromBody] CreateOrganSarfaslCommand request)
    => await Create<CreateOrganSarfaslCommand, long>(request);

        [RoleRequirement("Organ")]
        [HttpPut("UpdateOrganSarfasl")]
        public async Task<IActionResult> UpdateOrganSarfasl([FromBody] UpdateOrganSarfaslCommand request)
          => await Edit(request);

        [RoleRequirement("Organ")]
        [HttpDelete("DeleteOrganSarfasl")]
        public async Task<IActionResult> DeleteOrganSarfasl([FromBody] DeleteOrganSarfaslCommand request)
          => await Delete(request);
        #endregion

        #region Queries

        [RoleRequirement("Organ")]
        [HttpGet("GetOrganSarfaslById")]
        public async Task<IActionResult> GetOrganSarfaslById([FromQuery] GetOrganSarfaslByIdQuery query)
            => await Query<GetOrganSarfaslByIdQuery, GetOrganSarfaslByIdResponse>(query);

        [RoleRequirement("Organ")]
        [HttpGet("GetOrganSarfasls")]
        public async Task<IActionResult> GetOrganSarfasls([FromQuery] GetOrganSarfaslsByOrganIdQuery query)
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

            return await Query<GetOrganSarfaslsQuery, DataResult<List<GetOrganSarfaslsResponse>>>(new GetOrganSarfaslsQuery() { OrganId = long.Parse(organId), ProvinceId = query.ProvinceId, SarfaslId = query.SarfaslId, PageNumber = query.PageNumber, NeedTotalCount = query.NeedTotalCount, PageSize = query.PageSize, SortAscending = query.SortAscending, SortBy = query.SortBy });

        }

        #endregion

        #endregion
    }
}
