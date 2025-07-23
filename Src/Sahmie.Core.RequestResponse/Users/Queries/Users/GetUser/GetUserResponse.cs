using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetUser;

public class GetUserResponse
{
    public required long Id { get; set; }
    public required string NationalCode { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string MobileNo { get; set; }
    public required long ManegmentPanelUserId { get; set; }
    public required long ProvinceId { get; set; }
    public required long OrganId { get; set; }
}
 