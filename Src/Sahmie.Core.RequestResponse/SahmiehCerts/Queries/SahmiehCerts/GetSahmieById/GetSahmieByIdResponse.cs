using Maad.Core.Domain.Toolkits.ValueObjects;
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
    public NationalCode NationalCode { get; set; }
    public FullName FullName { get; set; }
    public Title FatherName { get; set; }
    public long? SanadNumber { get; set; }
    public Mobile Mobile { get; set; }
    public DateTime BirthDate { get; set; }
    public long CityBirthPlaceId { get; set; }
    public long CityDispatchId { get; set; }
    public PostalCode PostalCode { get; set; }
    public string Iban { get; set; }
    public string Address { get; set; }
    public bool IsRegisteredInKarevan { get; set; }
    public long? KargroupId { get; set; }
}
