namespace Sahmie.Core.Domain.Periods.Parameters
{
    public record OrganSarfaslCreateParameter(long PeriodId, long SubPeriodId, long OrganId, long ProvinceId, int SahmiehCount, long ManagerUserId, long SarfaslId);
}
