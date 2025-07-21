
using Maad.Core.ApplicationServices.Queries;
using Maad.EndPoints.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.UpdateOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.CreatePeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.DeletePeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.UpdatePeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.UpdateSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.CreateSubPeriod;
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
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsByPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsDropDown;
using Sahmie.Endpoint.Api.Attributes;

namespace Sahmie.Endpoint.Api.Controllers
{
    //[TokenRequirement]
    [Route("api/[controller]")]
    public class PeriodController : BaseController
    {
        #region Period
        #region Commands

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPost("CreatePeriod")]
        //[RoleRequirement("Operator, Manager, Supervisor, Security")] 
        public async Task<IActionResult> CreatePeriod([FromBody] CreatePeriodCommand request)
    => await Create<CreatePeriodCommand, long>(request);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdatePeriod")]
        public async Task<IActionResult> UpdatePeriod([FromBody] UpdatePeriodCommand request)
          => await Edit(request);

        [RoleRequirement("managementpanel, setad")]
        [HttpDelete("Deleteperiod")]
        public async Task<IActionResult> Deleteperiod([FromQuery] DeletePeriodCommand request)
          => await Delete(request);
        #endregion 

        #region Queries

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetPeriods")]
        public async Task<IActionResult> GetPeriods([FromQuery] GetPeriodsQuery query)
            => await Query<GetPeriodsQuery, DataResult<List<GetPeriodsResponse>>>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetPeriodsDropDown")]
        public async Task<IActionResult> GetPeriodsDropDown([FromQuery] GetPeriodsDropDownQuery query)
           => await Query<GetPeriodsDropDownQuery, List<GetPeriodsDropDownResponse>>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetPeriodById")]
        public async Task<IActionResult> GetPeriodById([FromQuery] GetPeriodByIdQuery query)
            => await Query<GetPeriodByIdQuery, GetPeriodByIdResponse>(query);
        #endregion

        #endregion

        #region SubPeriod
        #region Commands

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPost("CreateSubPeriod")]

        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        public async Task<IActionResult> CreateSubPeriod([FromBody] CreateSubPeriodCommand request)
    => await Create<CreateSubPeriodCommand, long>(request);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdateSubPeriod")]
        public async Task<IActionResult> UpdateSubPeriod([FromBody] UpdateSubPeriodCommand request)
          => await Edit(request);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpDelete("Deleteperiod")]
        //public async Task<IActionResult> Deleteperiod([FromQuery] DeleteperiodCommand request)
        //  => await Delete(request);
        #endregion 

        #region Queries

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSubPeriodById")]
        public async Task<IActionResult> GetSubPeriodById([FromQuery] GetSubPeriodByIdQuery query)
            => await Query<GetSubPeriodByIdQuery, GetSubPeriodByIdResponse>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSubPeriodByTitle")]
        public async Task<IActionResult> GetSubPeriodByTitle([FromQuery] GetSubPeriodByTitleQuery query)
           => await Query<GetSubPeriodByTitleQuery, GetSubPeriodByTitleResponse>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSubPeriodsByPeriodId")]
        public async Task<IActionResult> GetSubPeriodsByPeriodId([FromQuery] GetSubPeriodsByPeriodIdQuery query)
            => await Query<GetSubPeriodsByPeriodIdQuery, List<GetSubPeriodsByPeriodIdResponse>>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSubPeriodsDropDown")]
        public async Task<IActionResult> GetSubPeriodsDropDown([FromQuery] GetSubPeriodsDropDownQuery query)
            => await Query<GetSubPeriodsDropDownQuery, List<GetSubPeriodsDropDownResponse>>(query);

        #endregion

        #endregion

        #region Sarfasl
        #region Commands

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPost("CreateSarfasl")]

        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        public async Task<IActionResult> CreateSarfasl([FromBody] CreateSarfaslCommand request)
    => await Create<CreateSarfaslCommand, long>(request);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdateSarfasl")]
        public async Task<IActionResult> UpdateSarfasl([FromBody] UpdateSarfaslCommand request)
          => await Edit(request);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpDelete("Deleteperiod")]
        //public async Task<IActionResult> Deleteperiod([FromQuery] DeleteperiodCommand request)
        //  => await Delete(request);
        #endregion

        #region Queries

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSarfaslById")]
        public async Task<IActionResult> GetSarfaslById([FromQuery] GetSarfaslByIdQuery query)
            => await Query<GetSarfaslByIdQuery, GetSarfaslByIdResponse>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSarfaslByTitle")]
        public async Task<IActionResult> GetSarfaslByTitle([FromQuery] GetSarfaslByTitleQuery query)
           => await Query<GetSarfaslByTitleQuery, GetSarfaslByTitleResponse>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSarfaslsBySubPeriodId")]
        public async Task<IActionResult> GetSarfaslsBySubPeriodId([FromQuery] GetSarfaslsBySubPeriodIdQuery query)
            => await Query<GetSarfaslsBySubPeriodIdQuery, List<GetSarfaslsBySubPeriodIdResponse>>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSarfasls")]
        public async Task<IActionResult> GetSarfasls([FromQuery] GetSarfaslsQuery query)
            => await Query<GetSarfaslsQuery, DataResult<List<GetSarfaslsResponse>>>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetSarfaslsByOrganIdDropDown")]
        public async Task<IActionResult> GetSarfaslsByOrganIdDropDown([FromQuery] GetSarfaslsByOrganIdDropDownQuery query)
            => await Query<GetSarfaslsByOrganIdDropDownQuery, List<GetSarfaslsByOrganIdDropDownResponse>>(query);

        #endregion

        #endregion

        #region OrganSarfasl
        #region Commands

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPost("CreateOrganSarfasl")] 
        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        public async Task<IActionResult> CreateOrganSarfasl([FromBody] CreateOrganSarfaslCommand request)
    => await Create<CreateOrganSarfaslCommand, long>(request);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdateOrganSarfasl")]
        public async Task<IActionResult> UpdateOrganSarfasl([FromBody] UpdateOrganSarfaslCommand request)
          => await Edit(request);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpDelete("Deleteperiod")]
        //public async Task<IActionResult> Deleteperiod([FromQuery] DeleteperiodCommand request)
        //  => await Delete(request);
        #endregion

        #region Queries

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetOrganSarfaslById")]
        public async Task<IActionResult> GetOrganSarfaslById([FromQuery] GetOrganSarfaslByIdQuery query)
            => await Query<GetOrganSarfaslByIdQuery, GetOrganSarfaslByIdResponse>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetOrganSarfasls")]
        public async Task<IActionResult> GetOrganSarfasls([FromQuery] GetOrganSarfaslsQuery query)
            => await Query<GetOrganSarfaslsQuery, DataResult<List<GetOrganSarfaslsResponse>>>(query);

        #endregion

        #endregion
    }
}
