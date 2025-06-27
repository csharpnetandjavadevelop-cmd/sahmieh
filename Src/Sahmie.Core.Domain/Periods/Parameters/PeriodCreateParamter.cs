using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.Domain.Periods.Parameters
{
    // Parameter records
    public record PeriodCreateParamter(DateTime FromDate, DateTime ToDate, string Title, PeriodType Type);
}
