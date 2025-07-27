using FluentValidation;
using Maad.Utilities.Services.Localizations;  

namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsersInRoles;

public class GetUsersInRolesValidator : AbstractValidator<GetUsersInRolesQuery>
{
    public GetUsersInRolesValidator(ITranslator translator)
    {
        
    }
}
