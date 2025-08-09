using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Periods.Enums;

namespace Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionByLetterNo;

public class GetExceptionByLetterNoResponse
{
    public required long Id { get; set; }
    public required string NationalCode { get; set; }
    public DateTime BirthDate { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Father { get; set; }
    public byte SexId { get; set; } 
    public string Sex { get; set; } 
    public long LetterNo { get; set; }
    public string Description { get; set; }
    public byte TypeId { get; set; }
    public string Type { get; set; }
    public long Year { get; set; }
}
