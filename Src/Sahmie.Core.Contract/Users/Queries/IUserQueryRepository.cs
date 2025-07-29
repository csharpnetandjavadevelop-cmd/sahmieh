using Maad.Core.ApplicationServices.Queries;
using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Sahmie.Core.RequestResponse.Users.Queries.UsersInRoles.GetUsersInRoles;

namespace Sahmie.Core.Contract.Users.Queries
{
    public interface IUserQueryRepository : IQueryRepository
    {
        Task<DataResult<List<GetUsersResponse>>> GetUsersAsync(GetUsersQuery query);
        Task<List<GetUsersInRolesResponse>> GetUsersInRolesAsync(string nationalCode);
    }
}
