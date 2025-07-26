
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography.X509Certificates;
using Sahmie.Core.Contract.Users.Queries;

namespace Sahmie.Shared.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly IUserQueryRepository _userQueryRepository;

        public TokenService(IConfiguration configuration, IUserQueryRepository userQueryRepository)
        {
            _configuration = configuration;
            _userQueryRepository = userQueryRepository;
        }

        public static string GenerateJWT(string userId, IList<Claim> claims, IConfiguration configuration)
        {
            var jwt = configuration.GetSection(nameof(Jwt)).Get<Jwt>();
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            claims.Add(new Claim("UserId", userId));
            //Create Security Token object by giving required parameters    
            var token = new JwtSecurityToken(jwt.Issuer,
                jwt.Audience,
                claims,
                expires: DateTime.Now.AddMinutes(jwt.TokenTimeInMintue),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public static string GenerateJWTSettings(string userId, IList<Claim> claims, IConfiguration configuration)
        {
            var jwt = configuration.GetSection(nameof(JwtSettings)).Get<JwtSettings>();
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            claims.Add(new Claim("UserId", userId));
            //Create Security Token object by giving required parameters    
            var token = new JwtSecurityToken(jwt.ValidIssuer,
                jwt.ValidAudience,
                claims,
                expires: DateTime.Now.AddMinutes(jwt.TokenTimeInMintue),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public static bool IsValidToken(HttpContext httpContext, IConfiguration configuration, out ClaimsPrincipal principal)
        {
            try
            {
                principal = GetClaims(httpContext, configuration);
                return true;
            }
            catch
            {
                principal = null;
                return false;
            }
        }


        public static JwtSecurityToken IsValidTokenExternal(string ssoName, string token, HttpContext httpContext, IConfiguration configuration, out ClaimsPrincipal principal)
        {
            var jwtSettings = configuration.GetSection(ssoName).Get<JwtSettings>();
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = jwtSettings.ValidateIssuer,
                ValidIssuer = jwtSettings.ValidIssuer,

                ValidateAudience = jwtSettings.ValidateAudience,
                ValidAudience = jwtSettings.ValidAudience,

                ValidateIssuerSigningKey = jwtSettings.ValidateIssuerSigningKey,
                IssuerSigningKey = jwtSettings.ValidateIssuerSigningKey ? new X509SecurityKey(new X509Certificate2(jwtSettings.IssuerSigningKeyAddress, jwtSettings.IssuerSigningKeyPass)) : null,
                SignatureValidator = delegate (string token, TokenValidationParameters parameters)
                {
                    var jwt = new JwtSecurityToken(token);
                    return jwt;
                },

                RequireExpirationTime = jwtSettings.RequireExpirationTime,
                ValidateLifetime = jwtSettings.ValidateLifetime
            };
            validationParameters.RequireSignedTokens = jwtSettings.ValidateIssuerSigningKey;
            try
            {
                principal = new JwtSecurityTokenHandler().ValidateToken(token, validationParameters, out var rawValidatedToken);

                //var principals = GetClaims(httpContext, configuration);
                //string nc = "";
                //if (!principal.Claims.Any(x => x.Type.ToLower() == "nationalcode"))
                //{
                //    principal = null;
                //}
                //else
                //{
                //    nc = principal.Claims.Where(x => x.Type.ToLower() == "nationalcode").FirstOrDefault().Value;
                //}

                //var user = _userQueryRepository.GetUsersAsync(new Core.RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { NationalCode = nc }).Result.Data.FirstOrDefault();
                //if (user != null)
                //{
                //    Claim claim_OrganId = new Claim("OrganId", user.OrganId.ToString());
                //    Claim claim_ProvinceId = new Claim("ProvinceId", user.ProvinceId.ToString());

                //    principals.Claims.ToList().Add(claim_OrganId);
                //    principals.Claims.ToList().Add(claim_ProvinceId);
                //}

                return (JwtSecurityToken)rawValidatedToken;
            }
            catch (SecurityTokenValidationException e)
            {
                principal = new ClaimsPrincipal();
                return null;
            }
        }

        private static ClaimsPrincipal GetClaims(HttpContext httpContext, IConfiguration configuration)
        {
            var token = httpContext.Request.Headers["Authorization"];
            var Key = configuration.GetValue<string>("jwt:key");
            var Issuer = configuration.GetValue<string>("jwt:Issuer");
            var Audience = configuration.GetValue<string>("jwt:Audience");

            IdentityModelEventSource.ShowPII = true;

            SecurityToken validatedToken;
            TokenValidationParameters validationParameters = new TokenValidationParameters();

            validationParameters.ValidateLifetime = true;

            validationParameters.ValidAudience = Audience.ToLower();
            validationParameters.ValidIssuer = Issuer.ToLower();
            validationParameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));

            ClaimsPrincipal principal = new JwtSecurityTokenHandler().ValidateToken(token, validationParameters, out validatedToken);

            return principal;
        }


        public static bool IsValidToken(HttpContext httpContext, IConfiguration configuration)
        {
            try
            {
                GetClaims(httpContext, configuration);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static Guid ExtractUserId(HttpContext httpContext, IConfiguration configuration)
        {
            ClaimsPrincipal principal = GetClaims(httpContext, configuration);

            return new Guid(principal?.FindFirst("Id")?.Value);
        }
        public static string ExtractClaimRole(HttpContext httpContext, IConfiguration configuration)
        {
            ClaimsPrincipal principal = GetClaims(httpContext, configuration);

            return principal?.FindFirst("Role")?.Value;
        }

        public IEnumerable<string> GetRoles(HttpContext context)
        {
            try
            {

                var jwtToken = GetValidatedToken(context);

                var roles = jwtToken.Claims.FirstOrDefault(x => x.Type == "Role").Value;

                return roles.Split(',');
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }

        public string GetName(HttpContext context)
        {
            try
            {

                var jwtToken = GetValidatedToken(context);

                var firstName = jwtToken.Claims.FirstOrDefault(x => x.Type == "FirstName").Value;
                var lastName = jwtToken.Claims.FirstOrDefault(x => x.Type == "LastName").Value;

                return $"{firstName} {lastName}";
            }
            catch (Exception)
            {
                return "";
            }
        }

        public bool IsValid(HttpContext context)
        {

            try
            {
                GetValidatedToken(context);

                return true;
            }
            catch (Exception exp)
            {
                return false;
            }
        }

        private JwtSecurityToken GetValidatedToken(HttpContext context)
        {
            string token = GetRawToken(context);

            var tokenHandler = new JwtSecurityTokenHandler();

            var secret = _configuration.GetValue<string>("jwt:key");
            var issuer = _configuration.GetValue<string>("jwt:Issuer");
            var audience = _configuration.GetValue<string>("jwt:Audience");

            var key = Encoding.UTF8.GetBytes(secret);

            tokenHandler.ValidateToken(token, new TokenValidationParameters()
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidIssuer = issuer,
                ValidAudience = audience,

                //set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                ClockSkew = TimeSpan.Zero

            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;

            return jwtToken;
        }

        private string GetRawToken(HttpContext context)
        {
            return context.Request.Cookies["Authorization"]?.Split(" ").Last();
        }
    }
}
