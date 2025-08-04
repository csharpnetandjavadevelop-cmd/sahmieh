using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetAllKarevanOmreh;

public class GetAllKarevanOmrehQuery : PageQuery<List<GetAllKarevanValueLabel>>
{
    public long ProvinceId { get; set; }
}
