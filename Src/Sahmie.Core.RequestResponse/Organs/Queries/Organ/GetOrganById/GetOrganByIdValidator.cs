using CompletionInfo.Core.Domain.Common.Translators;
using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponce.Organs.Queries.Organs.GetOrganById;

public class GetOrganByIdValidator : AbstractValidator<GetOrganByIdQuery>
{
    public GetOrganByIdValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetOrganByIdQuery.Id)]);
    }
}
