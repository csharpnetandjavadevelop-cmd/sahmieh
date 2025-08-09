using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptions;

public class GetExceptionsQuery : PageQuery<DataResult<List<GetExceptionsResponse>>>
{
    public PeriodType? PeriodType { get; set; }
    public long? Year { get; set; }
    public string? NationalCode { get; set; }
}
