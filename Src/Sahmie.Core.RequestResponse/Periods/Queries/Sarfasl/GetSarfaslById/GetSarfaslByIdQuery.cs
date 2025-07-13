using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslById;

public class GetSarfaslByIdQuery : IQuery<GetSarfaslByIdResponse>
{
    public long Id { get; set; } 
}
