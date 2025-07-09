using Maad.EndPoints.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.CreateOrgan;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.UpdateOrgan;
using Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrganById;
using Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrganByTitle;
using Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrgans;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.UpdateOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslsBySarfaslId;

namespace Sahmie.Endpoint.Api.Controllers
{
    //[TokenRequirement]
    [Route("api/[controller]")]
    public class OrganController : BaseController
    {  
        #region OrganSarfasl
        #region Commands

        [HttpPost("CreateOrgan")]

        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        //[RoleRequirement("ManagementPanel, setad")]
        public async Task<IActionResult> CreateOrgan([FromBody] CreateOrganCommand request)
    => await Create<CreateOrganCommand, long>(request);

        //[RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdateOrgan")]
        public async Task<IActionResult> UpdateOrgan([FromBody] UpdateOrganCommand request)
          => await Edit(request);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpDelete("Deleteperiod")]
        //public async Task<IActionResult> Deleteperiod([FromQuery] DeleteperiodCommand request)
        //  => await Delete(request);
        #endregion 

        #region Queries

        [HttpGet("GetOrganById")]
        public async Task<IActionResult> GetOrganById([FromQuery] GetOrganByIdQuery query)
            => await Query<GetOrganByIdQuery, GetOrganByIdResponse>(query);

        [HttpGet("GetOrganByTitle")]
        public async Task<IActionResult> GetOrganByTitle([FromQuery] GetOrganByTitleQuery query)
           => await Query<GetOrganByTitleQuery, GetOrganByTitleResponse>(query);

        [HttpGet("GetOrgans")]
        public async Task<IActionResult> GetOrgans([FromQuery] GetOrgansQuery query)
            => await Query<GetOrgansQuery, List<GetOrgansResponse>>(query);

        #endregion

        #endregion
    }
}
