using Maad.Core.ApplicationServices.Queries;
using Maad.EndPoints.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.UpdateSahmie;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;
using Sahmie.Endpoint.Api.Attributes;

namespace Sahmie.Endpoint.Api.Controllers
{
    //[TokenRequirement]
    [Route("api/[controller]")]
    public class SahmieController : BaseController
    {
        #region SahmiehCertificate
        #region Commands

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPost("CreateSahmie")] 
        //[RoleRequirement("Operator, Manager, Supervisor, Security")]
        public async Task<IActionResult> CreateSahmie([FromBody] CreateSahmieCommand request)
    => await Create<CreateSahmieCommand, long>(request);

        [RoleRequirement("ManagementPanel, setad")]
        [HttpPut("UpdateSahmie")]
        public async Task<IActionResult> UpdateSahmie([FromBody] UpdateSahmieCommand request)
          => await Edit(request);

        //[RoleRequirement("ManagementPanel, setad")]
        //[HttpDelete("Deleteperiod")]
        //public async Task<IActionResult> Deleteperiod([FromQuery] DeleteperiodCommand request)
        //  => await Delete(request);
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
