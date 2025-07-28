using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.Domain.Periods.Parameters
{
    public record SarfaslCreateParameter(long SubPeriodId, string Title, long OrganId, bool IsActive, int SahmiehCount, long managerUserId, int TypeRegistry, int NotDispatchYears/*, long? KargroupId*/, bool IsFollowParent, bool IsKarevanMandetory);
}
