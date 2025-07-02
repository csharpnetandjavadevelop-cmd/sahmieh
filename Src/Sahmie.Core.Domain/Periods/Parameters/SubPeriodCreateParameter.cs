namespace Sahmie.Core.Domain.Periods.Parameters
{
    public record SubPeriodCreateParameter(DateTime FromDate, DateTime ToDate, string Title, string Description, long PeriodId);
}
