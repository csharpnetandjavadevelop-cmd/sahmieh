using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;

public class GetOrganByIdResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; } 
    public required string TypeOrganTitle { get; set; }
    public required string TypeOrganEngTitle { get; set; }
    public required long TypeOrganId { get; set; }
    public required bool IsWebService { get; set; }
    public required long ProvinceId { get; set; }
    public required string ProvinceTitle { get; set; }
}
