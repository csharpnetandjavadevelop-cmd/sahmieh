using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslById;

public class GetSarfaslByIdQuery(long id) : IQuery<GetSarfaslByIdResponse>
{
    public long Id { get; set; } = id;
}
