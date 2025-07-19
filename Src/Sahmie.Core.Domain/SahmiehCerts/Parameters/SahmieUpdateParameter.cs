using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.Domain.SahmiehCerts.Parameters
{
    public record SahmieUpdateParameter(long Id,
                                           long PeriodId,
                                           long SubPeriodId,
                                           long SarfaslId,
                                           long OrganSarfaslId,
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
                                           string Iban,
                                           string Address,
                                           long? KargroupId,
                                           bool IsRegisteredInKarevan);
}
