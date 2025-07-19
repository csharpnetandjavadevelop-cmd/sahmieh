using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;

public class GetUsersQuery : PageQuery<DataResult<List<GetUsersResponse>>>
{
    public long? Id { get; set; }
    public string? Mobile { get; set; }
    public string? NationalCode { get; set; }
}
