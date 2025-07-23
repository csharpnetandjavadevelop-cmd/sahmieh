using Sahmie.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using Org.BouncyCastle.Asn1.Cmp;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Sahmie.Endpoint.Api.Attributes
{
    public class RoleRequirementAttribute : TypeFilterAttribute
    {
        public RoleRequirementAttribute(string roles) : base(typeof(RoleRequirementFilter))
        {
            Arguments = new object[] { roles };
        }
    }

    public class RoleRequirementFilter : IAuthorizationFilter
    {
        private readonly IConfiguration configuration;
        private readonly string[] Roles;
        

        public RoleRequirementFilter(IConfiguration configuration, string roles)
        {
            this.configuration = configuration;
            Roles = roles.Split(',');
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(token))
            {
                var handler = new JwtSecurityTokenHandler();
                token = token.Replace("Bearer ", "");

                var jwtSettings = configuration.GetSection(nameof(JwtSettings)).Get<JwtSettings>();
                JwtSecurityToken tokenS;
                if (jwtSettings.ValidateToken)
                {
                    tokenS = ValidateToken(token, configuration);
                    if (tokenS == null)
                    {
                        context.Result = new UnauthorizedResult();
                        return;
                    }
                }
                else
                    tokenS = handler.ReadToken(token) as JwtSecurityToken;

                var tokenRoles = tokenS.Claims.Where(claim => claim.Type.Equals("role")).Select(x => x.Value.Trim().ToLower()).ToList();
                bool hasAccess = false;
                foreach (string role in Roles)
                {
                    if (tokenRoles.Any(claim => claim.Equals("OAuthAdminAdministrator".ToLower()) || claim.Equals(role.Trim().ToLower())))
                    {
                        hasAccess = true;
                        break;
                    }
                }

                var identity = new ClaimsIdentity(tokenS.Claims, "basic");


             //   var claims = new[]
             //{
             //       new Claim("OrganId", "0"),
             //       new Claim("ProvinceId", "0"),

             //   };
                //identity.AddClaims(claims);

                context.HttpContext.User = new ClaimsPrincipal(identity);

                if (!hasAccess)
                    context.Result = new ForbidResult();
            }
            else
                context.Result = new UnauthorizedResult();
        }

        private static JwtSecurityToken ValidateToken(string token, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection(nameof(Jwt)).Get<Jwt>();
            var validationParameters = new TokenValidationParameters
            {
                //ValidateIssuer = jwtSettings.ValidateIssuer,
                //ValidIssuer = jwtSettings.ValidIssuer,
                ValidIssuer = jwtSettings.Issuer,

                //ValidateAudience = jwtSettings.ValidateAudience,
                //ValidAudience = jwtSettings.ValidAudience,
                ValidAudience = jwtSettings.Audience,

                //ValidateIssuerSigningKey = jwtSettings.ValidateIssuerSigningKey,
                //IssuerSigningKey = jwtSettings.ValidateIssuerSigningKey ? new X509SecurityKey(new X509Certificate2(jwtSettings.IssuerSigningKeyAddress, jwtSettings.IssuerSigningKeyPass)) : null,
                SignatureValidator = delegate (string token, TokenValidationParameters parameters)
                {
                    var jwt = new JwtSecurityToken(token);
                    return jwt;
                },

                //RequireExpirationTime = jwtSettings.RequireExpirationTime,
                //ValidateLifetime = jwtSettings.ValidateLifetime
            };
            //validationParameters.RequireSignedTokens = jwtSettings.ValidateIssuerSigningKey;
            try
            {
                var principal = new JwtSecurityTokenHandler().ValidateToken(token, validationParameters, out var rawValidatedToken);
                return (JwtSecurityToken)rawValidatedToken;
            }
            catch (SecurityTokenValidationException e)
            {
                return null;
            }
        }
    }
}