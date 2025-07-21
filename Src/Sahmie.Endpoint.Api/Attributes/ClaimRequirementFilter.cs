using Sahmie.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;


namespace Sahmie.Endpoint.Api.Attributes;

public class ClaimRequirementFilter : IAuthorizationFilter
{
    readonly Claim _claim;
    private readonly IConfiguration _configuration;

    public ClaimRequirementFilter(Claim claim, IConfiguration configuration)
    {
        _claim = claim;
        _configuration = configuration;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        string claims = TokenService.ExtractClaimRole(context.HttpContext, _configuration) ?? "";
        var hasClaim = claims.Contains(_claim.Value);
        if (!string.IsNullOrEmpty(claims) && !hasClaim)
        {
            context.Result = new ForbidResult();
        }
    }
}
