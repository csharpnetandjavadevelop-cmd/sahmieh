using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Users.Queries.UsersInRoles.GetUsersInRoles;

public class GetUsersInRolesQuery : PageQuery<List<GetUsersInRolesResponse>>
{
    public long? Id { get; set; }
    public string? Mobile { get; set; }
    public string? NationalCode { get; set; }
}
