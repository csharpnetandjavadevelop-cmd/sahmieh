namespace Sahmie.Core.Domain.Periods.Parameters
{
    public record SubPeriodUpdateParameter(long id,DateTime FromDate, DateTime ToDate, string Title, string Description, long PeriodId);
}
