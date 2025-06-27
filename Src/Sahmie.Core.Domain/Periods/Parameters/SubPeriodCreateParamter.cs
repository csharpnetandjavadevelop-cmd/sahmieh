namespace Sahmie.Core.Domain.Periods.Parameters
{
    public record SubPeriodCreateParamter(DateTime FromDate, DateTime ToDate, string Title, string Description, long PeriodId);
}
