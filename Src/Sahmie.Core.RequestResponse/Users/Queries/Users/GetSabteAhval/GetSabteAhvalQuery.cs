using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetSabteAhval;

public class GetSabteAhvalQuery : IQuery<GetSabteAhvalResponse>
{
    public string NationalCode { get; set; }
    public DateTime BirthDate { get; set; }
}
