namespace Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrganById;

public class GetOrganByIdResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
}
