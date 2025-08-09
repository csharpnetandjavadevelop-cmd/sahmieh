using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;

namespace Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionById;

public class GetExceptionByIdQuery : IQuery<GetExceptionByIdResponse>
{
    public long Id { get; set; }
}
