using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;

public class GetSahmieByIdQuery(long id) : IQuery<GetSahmieByIdResponse>
{
    public long Id { get; set; } = id;
}
