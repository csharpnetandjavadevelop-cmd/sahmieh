using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsForExcel;
public class GetSarfaslsForExcelQuery : IQuery<DataResult<List<GetSarfaslsForExcelResponse>>>
{
    public string? Title { get; set; }
    public long? SubPeriodId { get; set; }
    public long? OrganId { get; set; }
    public int? TypeRegister { get; set; }
    public long? PeriodId { get; set; }
}
