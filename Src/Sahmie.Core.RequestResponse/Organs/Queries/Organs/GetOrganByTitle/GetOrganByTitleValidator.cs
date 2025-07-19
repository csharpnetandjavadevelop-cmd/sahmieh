using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganByTitle;

public class GetOrganByTitleValidator : AbstractValidator<GetOrganByTitleQuery>
{
    public GetOrganByTitleValidator(ITranslator translator)
    {
        RuleFor(q => q.Title)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetOrganByTitleQuery.Title)]);
    }
}
