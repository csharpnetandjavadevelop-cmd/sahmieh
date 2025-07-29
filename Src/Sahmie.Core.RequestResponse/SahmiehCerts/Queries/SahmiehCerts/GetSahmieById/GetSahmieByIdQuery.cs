using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;

public class GetSahmieByIdQuery : IQuery<GetSahmieByIdResponse>
{
    public long Id { get; set; } 
}
