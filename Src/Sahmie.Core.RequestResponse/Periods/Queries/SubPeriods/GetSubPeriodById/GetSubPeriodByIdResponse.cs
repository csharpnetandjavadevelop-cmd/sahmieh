using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;

public class GetSubPeriodByIdResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required DateTime FromDate { get; set; }
    public required DateTime ToDate { get; set; } 
    public string? Description { get; set; }
    public long PeriodId { get; set; }
}
