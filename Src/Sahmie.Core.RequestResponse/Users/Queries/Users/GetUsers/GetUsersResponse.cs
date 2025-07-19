using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;

public class GetUsersResponse
{
    public required long Id { get; set; }
    public required NationalCode NationalCode { get; set; }
    public required FullName FullName { get; set; }
    public required Mobile MobileNo { get; set; }
    public required long ManegmentPanelUserId { get; set; }
    public required long ProvinceId { get; set; }
    public required long OrganId { get; set; }
}
