using Maad.Core.ApplicationServices.Queries; 
using Maad.EndPoints.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.CreateException;
using Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.DeleteException;
using Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.UpdateException;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionById;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionByLetterNo;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptions;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionsByLetterNo;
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
    public class ExceptionController : BaseController
    {
        #region Exception
        #region Commands

        [RoleRequirement("Admin")]
        [HttpPost("CreateException")]  
        public async Task<IActionResult> CreateException([FromBody] CreateExceptionCommand request)
    => await Create<CreateExceptionCommand, long>(request);

        [RoleRequirement("Admin")]
        [HttpPut("UpdateException")]
        public async Task<IActionResult> UpdateException([FromBody] UpdateExceptionCommand request)
          => await Edit(request);

        [RoleRequirement("Admin")]
        [HttpDelete("DeleteException")]
        public async Task<IActionResult> DeleteException([FromBody] DeleteExceptionCommand request)
          => await Delete(request);
        #endregion 

        #region Queries
        [RoleRequirement("Admin")]
        [HttpGet("GetExceptionById")]
        public async Task<IActionResult> GetExceptionById([FromQuery] GetExceptionByIdQuery query)
            => await Query<GetExceptionByIdQuery, GetExceptionByIdResponse>(query);

        //[RoleRequirement("Admin")]
        //[HttpGet("GetExceptionByLetterNo")]
        //public async Task<IActionResult> GetOrganByLetterNo([FromQuery] GetExceptionByLetterNoQuery query)
        //   => await Query<GetExceptionByLetterNoQuery, GetExceptionByLetterNoResponse>(query);

        [RoleRequirement("Admin")]
        [HttpGet("GetExceptions")]
        public async Task<IActionResult> GetExceptions([FromQuery] GetExceptionsQuery query)
            => await Query<GetExceptionsQuery, DataResult<List<GetExceptionsResponse>>>(query);
         
        #endregion

        #endregion
    }
}
