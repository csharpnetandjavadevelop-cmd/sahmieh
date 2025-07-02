using CompletionInfo.Core.Domain.Common.Translators;
using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponce.Organs.Queries.Organs.GetOrganByTitle;

public class GetOrganByTitleValidator : AbstractValidator<GetOrganByTitleQuery>
{
    public GetOrganByTitleValidator(ITranslator translator)
    {
        RuleFor(q => q.Title)
            .NotEmpty()
            .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetOrganByTitleQuery.Title)]);
    }
}
