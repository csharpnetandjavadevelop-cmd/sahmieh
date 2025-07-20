using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriods;

public class GetPeriodsResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required string FromDate { get; set; }
    public required string ToDate { get; set; }
    public required PeriodType Type { get; set; }
    public string TypeString { get; set; }
    public required int Year { get; set; }
    //public bool HasSubPeriod { get; set; }
    public required List<SubPeriodsResponse> SubPeriods { get; set; }
}

public class SubPeriodsResponse
{
    public required long Id { get; set; }
    public required string Title { get; set; }
    public required string FromDate { get; set; }
    public required string ToDate { get; set; }
    public required string Description { get; set; }
    public required long PeriodId { get; set; }
    public required string PeriodTitle { get; set; }
}