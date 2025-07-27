using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieBankStatus;

public class GetSahmieBankStatusResponse
{
    public MelliObject? Melli { get; set; }
    public MellatObject? Mellat { get; set; }
}

public class MellatObject
{
    public long? HajRegNo { get; set; }
    public long? NationalCode { get; set; }
    public long? ZaerNumber { get; set; }
    public string? IdNo { get; set; }
    public string? Name { get; set; }
    public string? Family { get; set; }
    public string? FatherName { get; set; }
    public int? BirthDate { get; set; }
    public int? BranchCode { get; set; }
    public int? Sex { get; set; }
    public int? HajType { get; set; }
    public int? StatusX { get; set; }
    public int? CreateDate { get; set; }
    public int? TrustAmnt { get; set; }
    public int? StatusDate { get; set; }
    public int? SendDate { get; set; }
    public int? SendAmnt { get; set; }
    public int? SettleDate { get; set; }
    public int? Priority { get; set; }
    public long? GroupNo { get; set; }
}

public class MelliObject
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? FatherName { get; set; }
    public string? NationalCode { get; set; }
    public string? BirthDate { get; set; }
    public long? ZaerNumber { get; set; }
    public int? BranchCode { get; set; }
    public int? Priority { get; set; }
    public string? RegisterDate { get; set; }
    public string? ZaerStatus { get; set; }
    public long? FirstAmount { get; set; }
    public int? ZaerStatusCode { get; set; } 
}
