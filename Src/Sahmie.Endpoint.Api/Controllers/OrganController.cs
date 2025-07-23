using Maad.Core.ApplicationServices.Queries; 
using Maad.EndPoints.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.CreateOrgan;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.DeleteOrgan;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.UpdateOrgan;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganByTitle;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgansDropDown;
using Sahmie.Core.RequestResponse.Organs.Queries.TypesOrgans.GetTypesOrgans;
using Sahmie.Endpoint.Api.Attributes;

namespace Sahmie.Endpoint.Api.Controllers
{
    //[TokenRequirement]
    [Route("api/[controller]")]
    public class OrganController : BaseController
    {
        #region OrganSarfasl
        #region Commands

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPost("CreateOrgan")] 
        //[RoleRequirement("Operator, Manager, Supervisor, Security")] 
        public async Task<IActionResult> CreateOrgan([FromBody] CreateOrganCommand request)
    => await Create<CreateOrganCommand, long>(request);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdateOrgan")]
        public async Task<IActionResult> UpdateOrgan([FromBody] UpdateOrganCommand request)
          => await Edit(request);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpDelete("DeleteOrgan")]
        public async Task<IActionResult> DeleteOrgan([FromQuery] DeleteOrganCommand request)
          => await Delete(request);
        #endregion 

        #region Queries
        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetOrganById")]
        public async Task<IActionResult> GetOrganById([FromQuery] GetOrganByIdQuery query)
            => await Query<GetOrganByIdQuery, GetOrganByIdResponse>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetOrganByTitle")]
        public async Task<IActionResult> GetOrganByTitle([FromQuery] GetOrganByTitleQuery query)
           => await Query<GetOrganByTitleQuery, GetOrganByTitleResponse>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetOrgans")]
        public async Task<IActionResult> GetOrgans([FromQuery] GetOrgansQuery query)
            => await Query<GetOrgansQuery, DataResult<List<GetOrgansResponse>>>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetOrgansDropDown")]
        public async Task<IActionResult> GetOrgansDropDown([FromQuery] GetOrgansDropDownQuery query)
            => await Query<GetOrgansDropDownQuery, List<GetOrgansDropDownResponse>>(query);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpGet("GetTypesOrgans")]
        public async Task<IActionResult> GetTypesOrgans([FromQuery] GetTypesOrgansQuery query)
            => await Query<GetTypesOrgansQuery, List<GetTypesOrgansResponse>>(query);

        #endregion

        #endregion
    }
}
