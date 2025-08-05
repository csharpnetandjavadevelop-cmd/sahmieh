using Sahmie.Core.Domain.Common.Enums.MaritalStatus; 
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Periods.Entities;
using SingelWindow.CompletionInfo.GrpcClientService.protos.CompletionInfoUmrah;

namespace Sahmie.Core.Domain.SahmiehCerts.Parameters
{
    public record SahmieCreateParameter(long PeriodId,
                                           long SubPeriodId,
                                           long SarfaslId,
                                           long OrganSarfalId,
                                           string NationalCode,
                                           string FirstName,
                                           string LastName,
                                           string FatherName,
                                           long? SanadNumber,
                                           string MobileNumber,
                                           DateTime BirthDate,
                                           long CityBirthPlaceId,
                                           long CityDispatchId,
                                           string PostalCode,
                                           //string Iban,
                                           string Address,
                                           long? KargroupId,
                                           long? SanadNumberFollower,
                                           string NationalCodeFollower,
                                           Sex Sex,
                                           long JobId,
                                           long EducationId,
                                           MaritalStatus MaritalStatus,
                                           Religion Religion);
}
