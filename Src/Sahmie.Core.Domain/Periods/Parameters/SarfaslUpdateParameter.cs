using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.Domain.Periods.Parameters
{
    public record SarfaslUpdateParameter(long Id,long SubPeriodId, string Title, long OrganId, bool IsActive, int SahmiehCount, long managerUserId, int TypeRegistry, int NotDispatchYears/*, long? KargruopId*/, bool IsFollowParent, bool IsKarevanMandetory);
}
