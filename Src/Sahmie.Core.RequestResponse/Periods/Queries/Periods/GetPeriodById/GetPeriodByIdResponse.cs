using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodById;

public class GetPeriodByIdResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required DateTime FromDate { get; set; }
    public required DateTime ToDate { get; set; } 
    public required PeriodType Type { get; set; }
    public string TypeString { get; set; }
    public required int Year { get; set; }
}
