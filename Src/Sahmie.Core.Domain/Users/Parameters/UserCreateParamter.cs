namespace Sahmie.Core.Domain.Users.Parameters
{
    public record UserCreateParamter(string NationalCode,
                                     string FirstName,
                                     string LastName,
                                     string MobileNumber,
                                     long ManegmentPanelUserId,
                                     long ProvinceId,
                                     long KargozarNoUmrah,
                                     long KargozarNoHaj);
}
