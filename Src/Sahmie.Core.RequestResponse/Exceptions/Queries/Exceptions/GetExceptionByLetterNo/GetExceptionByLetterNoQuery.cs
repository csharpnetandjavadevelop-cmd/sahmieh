using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionByLetterNo;

namespace Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionsByLetterNo;

public class GetExceptionByLetterNoQuery : IQuery<GetExceptionByLetterNoResponse>
{
    public long LetterNo { get; set; }
}
