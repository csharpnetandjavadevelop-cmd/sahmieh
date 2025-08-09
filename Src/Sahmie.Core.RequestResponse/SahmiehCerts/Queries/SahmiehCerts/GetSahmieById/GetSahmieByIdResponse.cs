using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.Enums.MaritalStatus;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;

public class GetSahmieByIdResponse
{
    public required long Id { get; set; }
    public long PeriodId { get; set; }
    public long SubPeriodId { get; set; }
    public long SarfaslId { get; set; }
    public long OrganSarfalId { get; set; }
    public string NationalCode { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string FatherName { get; set; }
    public long? SanadNumber { get; set; }
    public string MobileNumber { get; set; }
    public DateTime BirthDate { get; set; }
    public string BirthDateShamsi { get; set; }
    public long ProvinceBirthPlaceId { get; set; }

    public long CityBirthPlaceId { get; set; }
    public long CityDispatchId { get; set; }
    public string PostalCode { get; set; }
    //public string Iban { get; set; }
    public string Address { get; set; }
    //public bool IsRegisteredInKarevan { get; set; }
    public string KarevanDetail { get; set; }
    public long? KargroupId { get; set; }
    public long? SanadNumberFollower { get; set; }
    public string? NationalCodeFollower { get; set; }
    public long JobId { get; set; }
    public long EducationId { get; set; }
    public MaritalStatus MaritalStatus { get; set; }
    public string Religion { get; set; }
    public byte ReligionId { get; set; }
}
