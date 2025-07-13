using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;

public class GetSahmieByIdQuery : IQuery<GetSahmieByIdResponse>
{
    public long Id { get; set; } 
}
