namespace Sahmie.Core.Domain.Users.Parameters
{
    public record UserCreateParameter(string NationalCode,
                                     string FirstName,
                                     string LastName,
                                     string MobileNumber,
                                     long ManegmentPanelUserId,
                                     long ProvinceId,
                                     long OrganId);
}
