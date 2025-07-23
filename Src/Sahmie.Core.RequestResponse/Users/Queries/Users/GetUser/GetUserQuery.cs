using Maad.Core.ApplicationServices.Queries;

namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetUser;

public class GetUserQuery : IQuery<GetUserResponse>
{ 
    public string Mobile { get; set; } 
}
