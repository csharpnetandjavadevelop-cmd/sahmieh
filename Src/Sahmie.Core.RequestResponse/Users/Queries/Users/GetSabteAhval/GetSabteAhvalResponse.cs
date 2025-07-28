using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetSabteAhval;

public class GetSabteAhvalResponse
{ 
    public required string FirstName { get; set; }
    public required string LastName { get; set; }    
    public required string FatherName { get; set; }    
    public required string sex { get; set; }    
    public required byte sexId { get; set; }    
    public required string DeathStatus { get; set; }
    public required string NationalCode { get; set; }
    public required string IdNo { get; set; }
    public required DateTime BirthDate { get; set; }
    public required string BirthDateShamsi { get; set; }
}
 