using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;
public class GetSarfaslsBySubPeriodIdQuery : IQuery<List<GetSarfaslsBySubPeriodIdResponse>>
{
    public long SubPeriodId { get; set; } 
}
