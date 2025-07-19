namespace Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;

public class GetOrgansResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string TypeOrgan { get; set; }
    public required long TypeOrganId { get; set; }
    public required bool IsWebService { get; set; }
    public required long ProvinceId { get; set; }
    //public required string ProvinceTitle { get; set; }
}
