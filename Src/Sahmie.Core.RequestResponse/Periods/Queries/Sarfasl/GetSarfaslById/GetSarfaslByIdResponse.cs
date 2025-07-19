using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslById;

public class GetSarfaslByIdResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required long SubPeriodId { get; set; } 
    public required long OrganId { get; set; }
    public required bool IsActive { get; set; }
    public required int SahmiehCount { get; set; }
    public required long ManagerUserId { get; set; }
    public required int TypeRegistry { get; set; }
    public required int NotDispatchYears { get; set; }
    public required long? KargroupId { get; set; }
    public required string OrganTitle { get; set; }
    public required bool IsFollowParent { get; set; }
}
