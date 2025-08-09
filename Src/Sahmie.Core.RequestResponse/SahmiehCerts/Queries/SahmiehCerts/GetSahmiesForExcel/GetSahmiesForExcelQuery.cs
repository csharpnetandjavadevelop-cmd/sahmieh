using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmiesForExcel;

public class GetSahmiesForExcelQuery : IQuery<DataResult<List<GetSahmiesForExcelResponse>>>
{
    public long? SarfaslId { get; set; }
    public string? NationalCode { get; set; }
    public PeriodType PeriodTypeId { get; set; }
}
