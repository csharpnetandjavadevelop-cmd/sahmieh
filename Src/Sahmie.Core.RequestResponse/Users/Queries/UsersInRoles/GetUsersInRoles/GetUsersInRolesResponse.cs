using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.RequestResponse.Users.Queries.UsersInRoles.GetUsersInRoles;

public class GetUsersInRolesResponse
{
    public required long UserId { get; set; }
    public required long RoleId { get; set; }
    public required string RoleTitle { get; set; } 
}