namespace Sahmie.Core.Domain.SahmiehCert.Parameters
{
    public record SahmieCertCreateParamter(long PeriodId,
                                           long SubPeriodId,
                                           long SarfaslId,
                                           string NationalCode,
                                           string FirstName,
                                           string LastName,
                                           string FatherName,
                                           long? SanadNumber,
                                           string MobileNumber,
                                           DateTime BirthDate,
                                           string BirthPlace);
}
