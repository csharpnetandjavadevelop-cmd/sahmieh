using FluentValidation;
using Maad.Utilities.Services.Localizations;  

namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;

public class GetUsersValidator : AbstractValidator<GetUsersQuery>
{
    public GetUsersValidator(ITranslator translator)
    {
        
    }
}
