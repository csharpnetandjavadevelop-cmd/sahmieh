using Maad.Core.Domain.ValueObjects;

namespace CompletionInfo.Core.Domain.Common.ValueObjects.Addresses;

public class Address : BaseValueObject<Address>
{
    #region Constructors

    public const int DETAIL_MAX_LENGTH = 500;

    private Address()
    {
    }
    public Address(string provinceName, string townShip, string zone, string village, string localityType,
                   string localityName, string subLocality, string street, string street2, double houseNumber,
                   string floor, string sideFloor, string? description, string buildingName, PostalCode postalCode)
    {
        //if (string.IsNullOrWhiteSpace(detail))
        //    throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(Detail));

        //if (detail.Length > DETAIL_MAX_LENGTH)
        //    throw new InvalidValueObjectStateException(TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(Detail), DETAIL_MAX_LENGTH.ToString());

        string[] FiveNumberPostalCodeForKashan = {"87131","87136","87137","87138","87139","87141","87146","87147",
                                                  "87148","87149","87151","87156","87157","87158","87159","87166",
                                                  "87167","87168","87169","87173","87176","87177","87178","87179",
                                                  "87181","87183","87186","87187","87188","87191","87193","87196",
                                                  "87197","87198","87199","87311","87316","87317","87318","87319",
                                                  "87331","87341","87351","87361","87371","87381","87391","87411",
                                                  "87413","87414","87416","87417","87418","87419","87431","87441",
                                                  "87451","87461","87471","87481","87491","87511","87516","87517",
                                                  "87518","87519","87531","87541","87551","87561","87571","87581",
                                                  "87591","87611","87641","87661","87671" };
        PostalCode = postalCode;

        string provinceAddress = $"استان {provinceName} ،";
        string townshipAddress = $"شهرستان {townShip} ،";
        string zoneAddress = !string.IsNullOrWhiteSpace(zone) ? $" بخش {zone} ،" : "";
        string villageAddres = !string.IsNullOrWhiteSpace(village) ? $" دهستان {village} ،" : "";
        string subLocalityAddress = !string.IsNullOrWhiteSpace(subLocality) ? $" محله {subLocality} ،" : "";
        string streetAddress = !string.IsNullOrWhiteSpace(street) ? $" {street} ،" : "";
        string street2Address = !string.IsNullOrWhiteSpace(street2) ? $" {street2} ،" : "";
        string descriptionAddress = !string.IsNullOrWhiteSpace(description) ? $" {description} ،" : "";
        string floorAddress = !string.IsNullOrWhiteSpace(floor) ? $" طبقه {floor} ،" : "";
        string houseNumberAddress = $" پلاک {houseNumber} ،";
        string buildingNameAddress = !string.IsNullOrWhiteSpace(buildingName) ? $" ساختمان {buildingName} ،" : "";
        string sideFloorAddress = !string.IsNullOrWhiteSpace(sideFloor) ? $" واحد {sideFloor}" : "";

        var fivePostalCode = postalCode.Value.Substring(0, 5);
        if (FiveNumberPostalCodeForKashan.Any(c => c.Contains(fivePostalCode)))
        {
            provinceAddress = $"استان کاشان ،";
            ProvinceName = "کاشان";
        }

        var addressPost = $"{provinceAddress} {townshipAddress} {zoneAddress} {villageAddres} {localityType} {localityName} ،{subLocalityAddress} {streetAddress} {street2Address} {houseNumberAddress} {buildingNameAddress} {descriptionAddress} {floorAddress} {sideFloorAddress}";

        Detail = addressPost;

    }

    #endregion

    #region Properties      

    public string Detail { get; private set; }
    public PostalCode PostalCode { get; private set; }

    public string ProvinceName { get; private set; }
    public string TownShip { get; private set; }
    public string Zone { get; private set; }
    public string Village { get; private set; }
    public string LocalityType { get; private set; }
    public string LocalityName { get; private set; }
    public string SubLocality { get; private set; }
    public string Street { get; private set; }
    public string Street2 { get; private set; }
    public double HouseNumber { get; private set; }
    public string Floor { get; private set; }
    public string SideFloor { get; private set; }
    public string BuildingName { get; private set; }
    public string Description { get; private set; }

    #endregion

    #region Methods

    protected IEnumerable<object> GetEqualityComponents()
    {
        yield return Detail;
        yield return PostalCode;
    }

    public override bool ObjectIsEqual(Address otherObject) => Detail == otherObject.Detail
                                                               && PostalCode == otherObject.PostalCode;

    public override int ObjectGetHashCode() => Detail.GetHashCode()
                                               * PostalCode.GetHashCode();

    #endregion
}
