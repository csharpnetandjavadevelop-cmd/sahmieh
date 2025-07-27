using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;

public class GetUsersResponse
{
    public required long Id { get; set; }
    public required string NationalCode { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string MobileNo { get; set; }
    public required long ManegmentPanelUserId { get; set; }
    public required long ProvinceId { get; set; }
    public required string ProvinceTitle { get; set; }
    public required long OrganId { get; set; }
    public required string OrganTitle { get; set; }
}

public class GetSSOUserByMobileResponse
{
    public required string userName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string father { get; set; }
    public required string email { get; set; }
    public required bool emailConfirmed { get; set; }
    public required string phoneNumber { get; set; }
    public required bool phoneNumberConfirmed { get; set; }
    public required bool lockoutEnabled { get; set; }
    public required bool twoFactorEnabled { get; set; }
    public required int accessFailedCount { get; set; }
    public required DateTime? lockoutEnd { get; set; }
    public required string id { get; set; }
    public string nationalCode { get; set; }
}
