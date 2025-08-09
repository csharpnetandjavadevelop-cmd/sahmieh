using Sahmie.Core.Domain.Common.Enums.MaritalStatus;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.Domain.SahmiehCerts.Parameters
{
    public record SahmieUpdateParameter(long CityBirthPlaceId,
                                           long CityDispatchId,
                                           string PostalCode,
                                           //string Iban,
                                           string Address,
                                           long? KargroupId,
                                           long JobId,
                                           long EducationId,
                                           MaritalStatus MaritalStatus);
}
