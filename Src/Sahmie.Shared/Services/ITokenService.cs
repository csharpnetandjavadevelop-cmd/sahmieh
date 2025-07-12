using Microsoft.AspNetCore.Http;

namespace Sahmie.Shared.Services
{
    public interface ITokenService
    {
        bool IsValid(HttpContext context);
        IEnumerable<string> GetRoles(HttpContext context);
        string GetName(HttpContext context);
    }
}
