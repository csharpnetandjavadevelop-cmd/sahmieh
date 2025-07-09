
using Maad.EndPoints.Web.Attribute;
using Maad.EndPoints.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.UpdateOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.CreatePeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.UpdatePeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.UpdateSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.CreateSubPeriod;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.UpdateSubPeriod;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslsBySarfaslId;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriods;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsByPeriodId;

namespace Sahmie.Endpoint.Api.Controllers
{
    //[TokenRequirement]
    [Route("api/[controller]")]
    public class PeriodController : BaseController
    {
        #region Period
        #region Commands

        [HttpPost("CreatePeriod")]

        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        //[RoleRequirement("ManagementPanel, setad")]
        public async Task<IActionResult> CreatePeriod([FromBody] CreatePeriodCommand request)
    => await Create<CreatePeriodCommand, long>(request);

        //[RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdatePeriod")]
        public async Task<IActionResult> UpdatePeriod([FromBody] UpdatePeriodCommand request)
          => await Edit(request);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpDelete("Deleteperiod")]
        //public async Task<IActionResult> Deleteperiod([FromQuery] DeleteperiodCommand request)
        //  => await Delete(request);
        #endregion 

        #region Queries

        [HttpGet("GetPeriods")]
        public async Task<IActionResult> GetPeriods([FromQuery] GetPeriodsQuery query)
            => await Query<GetPeriodsQuery, List<GetPeriodsResponse>>(query);

        [HttpGet("GetPeriodById")]
        public async Task<IActionResult> GetPeriodById([FromQuery] GetPeriodByIdQuery query)
            => await Query<GetPeriodByIdQuery, GetPeriodByIdResponse>(query);
        #endregion

        #endregion

        #region SubPeriod
        #region Commands

        [HttpPost("CreateSubPeriod")]

        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        //[RoleRequirement("ManagementPanel, setad")]
        public async Task<IActionResult> CreateSubPeriod([FromBody] CreateSubPeriodCommand request)
    => await Create<CreateSubPeriodCommand, long>(request);

        //[RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdateSubPeriod")]
        public async Task<IActionResult> UpdateSubPeriod([FromBody] UpdateSubPeriodCommand request)
          => await Edit(request);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpDelete("Deleteperiod")]
        //public async Task<IActionResult> Deleteperiod([FromQuery] DeleteperiodCommand request)
        //  => await Delete(request);
        #endregion 

        #region Queries

        [HttpGet("GetSubPeriodById")]
        public async Task<IActionResult> GetSubPeriodById([FromQuery] GetSubPeriodByIdQuery query)
            => await Query<GetSubPeriodByIdQuery, GetSubPeriodByIdResponse>(query);

        [HttpGet("GetSubPeriodByTitle")]
        public async Task<IActionResult> GetSubPeriodByTitle([FromQuery] GetSubPeriodByTitleQuery query)
           => await Query<GetSubPeriodByTitleQuery, GetSubPeriodByTitleResponse>(query);

        [HttpGet("GetSubPeriodsByPeriodId")]
        public async Task<IActionResult> GetSubPeriodsByPeriodId([FromQuery] GetSubPeriodsByPeriodIdQuery query)
            => await Query<GetSubPeriodsByPeriodIdQuery, List<GetSubPeriodsByPeriodIdResponse>>(query);

        #endregion

        #endregion

        #region Sarfasl
        #region Commands

        [HttpPost("CreateSarfasl")]

        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        //[RoleRequirement("ManagementPanel, setad")]
        public async Task<IActionResult> CreateSarfasl([FromBody] CreateSarfaslCommand request)
    => await Create<CreateSarfaslCommand, long>(request);

        //[RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdateSarfasl")]
        public async Task<IActionResult> UpdateSarfasl([FromBody] UpdateSarfaslCommand request)
          => await Edit(request);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpDelete("Deleteperiod")]
        //public async Task<IActionResult> Deleteperiod([FromQuery] DeleteperiodCommand request)
        //  => await Delete(request);
        #endregion 

        #region Queries

        [HttpGet("GetSarfaslById")]
        public async Task<IActionResult> GetSarfaslById([FromQuery] GetSarfaslByIdQuery query)
            => await Query<GetSarfaslByIdQuery, GetSarfaslByIdResponse>(query);

        [HttpGet("GetSarfaslByTitle")]
        public async Task<IActionResult> GetSarfaslByTitle([FromQuery] GetSarfaslByTitleQuery query)
           => await Query<GetSarfaslByTitleQuery, GetSarfaslByTitleResponse>(query);

        [HttpGet("GetSarfaslsBySubPeriodId")]
        public async Task<IActionResult> GetSarfaslsBySubPeriodId([FromQuery] GetSarfaslsBySubPeriodIdQuery query)
            => await Query<GetSarfaslsBySubPeriodIdQuery, List<GetSarfaslsBySubPeriodIdResponse>>(query);

        #endregion

        #endregion

        #region OrganSarfasl
        #region Commands

        [HttpPost("CreateOrganSarfasl")]

        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        //[RoleRequirement("ManagementPanel, setad")]
        public async Task<IActionResult> CreateOrganSarfasl([FromBody] CreateOrganSarfaslCommand request)
    => await Create<CreateOrganSarfaslCommand, long>(request);

        //[RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdateOrganSarfasl")]
        public async Task<IActionResult> UpdateOrganSarfasl([FromBody] UpdateOrganSarfaslCommand request)
          => await Edit(request);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpDelete("Deleteperiod")]
        //public async Task<IActionResult> Deleteperiod([FromQuery] DeleteperiodCommand request)
        //  => await Delete(request);
        #endregion 

        #region Queries

        [HttpGet("GetOrganSarfaslById")]
        public async Task<IActionResult> GetOrganSarfaslById([FromQuery] GetOrganSarfaslByIdQuery query)
            => await Query<GetOrganSarfaslByIdQuery, GetOrganSarfaslByIdResponse>(query);
        
        [HttpGet("GetOrganSarfaslsBySarfaslId")]
        public async Task<IActionResult> GetOrganSarfaslsBySarfaslId([FromQuery] GetOrganSarfaslsBySarfaslIdQuery query)
            => await Query<GetOrganSarfaslsBySarfaslIdQuery, List<GetOrganSarfaslsBySarfaslIdResponse>>(query);

        #endregion

        #endregion
    }
}
