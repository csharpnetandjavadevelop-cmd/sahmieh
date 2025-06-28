using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.Domain.Periods.Parameters
{
    public record SarfaslCreateParamter(long SubPeriodId, string Title, long OrganId, bool IsActive, int SahmiehCount, long managerUserId, TypeRegister TypeRegistry, int NotDispatchYears, long? KargruopId);
}
