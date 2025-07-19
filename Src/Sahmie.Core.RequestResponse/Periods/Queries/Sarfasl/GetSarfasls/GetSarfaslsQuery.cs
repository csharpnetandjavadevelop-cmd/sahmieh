using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfasls;
public class GetSarfaslsQuery : PageQuery<DataResult<List<GetSarfaslsResponse>>>
{
    public string? Title { get; set; }
    public long? SubPeriodId { get; set; }
    public long? OrganId { get; set; }
    public int? TypeRegister { get; set; }
    public long? PeriodId { get; set; }
}
