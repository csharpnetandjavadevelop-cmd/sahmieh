using FluentValidation;
using Maad.Utilities.Services.Localizations;
namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetUser;

public class GetUserValidator : AbstractValidator<GetUserQuery>
{
    public GetUserValidator(ITranslator translator)
    {
        RuleFor(q => q.Mobile)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetUserQuery.Mobile)])
           .NotNull()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_NULL, nameof(GetUserQuery.Mobile)]);
    }
}
