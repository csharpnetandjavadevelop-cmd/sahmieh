using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Periods.Enums;
using System.Text.Json.Serialization;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;

public class GetSahmiesQuery : PageQuery<DataResult<List<GetSahmiesResponse>>>
{
    public long? Id { get; set; }
    public long ProvinceId { get; set; }
    public long? OrganId { get; set; }
    public long? SarfaslId { get; set; }
    public string? NationalCode { get; set; }
    public PeriodType PeriodTypeId { get; set; }
}
