using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.Enums.Sex;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieBankStatus;

public class GetSahmieBankStatusResponse
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string FatherName { get; set; }
    public Sex sex { get; set; }
    public byte sexId { get; set; }
    public string DeathStatus { get; set; }
    public string NationalCode { get; set; }
    public string IdNo { get; set; }
    public DateTime BirthDate { get; set; }
    public string BirthDateShamsi { get; set; }
    public long SanadNumber { get; set; }
}
