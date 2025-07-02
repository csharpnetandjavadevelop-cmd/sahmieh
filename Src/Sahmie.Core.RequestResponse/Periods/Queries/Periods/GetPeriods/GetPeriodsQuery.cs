using Maad.Core.ApplicationServices.Queries;
using Maad.Infra.Data.MaadAttribute;

namespace Sahmie.Core.RequestResponce.Periods.Queries.Periods.GetPeriods;
[LogicallyDeleted(softdelete: true, retruninselect: true)]
public class GetPeriodsQuery : IQuery<List<GetPeriodsResponse>>
{
}
