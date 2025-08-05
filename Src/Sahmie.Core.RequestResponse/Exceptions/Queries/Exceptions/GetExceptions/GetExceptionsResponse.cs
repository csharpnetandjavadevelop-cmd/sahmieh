namespace Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptions;

public class GetExceptionsResponse
{
    public required long Id { get; set; }
    public required string NationalCode { get; set; }
    public DateTime BirthDate { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Father { get; set; }
    public byte Sex { get; set; }
    public long LetterNo { get; set; }
    public string Description { get; set; }
    public byte Type { get; set; }
    public long Year { get; set; }
}
