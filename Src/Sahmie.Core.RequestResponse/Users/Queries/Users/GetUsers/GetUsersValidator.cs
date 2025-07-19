using FluentValidation;
using Maad.Utilities.Services.Localizations;  

namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;

public class GetUsersValidator : AbstractValidator<GetUsersQuery>
{
    public GetUsersValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetUsersQuery.Id)]);
    }
}
