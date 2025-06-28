using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.Domain.SahmiehCert.Parameters
{
    public record SahmieCertCreateParamter(long PeriodId,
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
                                           string BirthPlace);
}
