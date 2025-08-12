using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Periods.Enums;
using System.Text.Json.Serialization;
//using Microsoft.AspNetCore.mvc.modelbinding;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.ReportSahmies;

public class ReportSahmiesQuery : PageQuery<DataResult<List<ReportSahmiesResponse>>>
{
    //[bindnever]
    //public long ProvinceId { get; set; }
    public long? SarfaslId { get; set; }
    public long? OrganId { get; set; }
    public string? NationalCode { get; set; }
    public PeriodType PeriodTypeId { get; set; }
}
