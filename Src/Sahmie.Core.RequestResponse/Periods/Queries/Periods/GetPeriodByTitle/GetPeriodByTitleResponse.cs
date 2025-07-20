using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodByTitle;

public class GetPeriodByTitleResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required DateTime FromDate { get; set; }
    public required DateTime ToDate { get; set; }
    public required PeriodType Type { get; set; }
    public required int Year { get; set; }
}
