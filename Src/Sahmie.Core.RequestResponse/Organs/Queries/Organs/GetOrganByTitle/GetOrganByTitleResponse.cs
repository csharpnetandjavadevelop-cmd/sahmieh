namespace Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganByTitle;

public class GetOrganByTitleResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string TypeOrganTitle { get; set; }
    public required bool IsWebService { get; set; }
    public required long ProvinceId { get; set; } 
}
