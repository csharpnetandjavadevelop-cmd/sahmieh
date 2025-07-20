using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.Domain.Periods.Parameters
{
    // Parameter records
    public record PeriodCreateParameter(DateTime FromDate, DateTime ToDate, string Title, PeriodType Type, int Year);
}
