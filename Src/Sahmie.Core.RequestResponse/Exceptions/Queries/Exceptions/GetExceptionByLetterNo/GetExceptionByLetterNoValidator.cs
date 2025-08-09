using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionsByLetterNo;

namespace Sahmie.Core.RequestResponse.Exceptions.Queries.Exceptions.GetExceptionByLetterNo;

public class GetExceptionByLetterNoValidator : AbstractValidator<GetExceptionByLetterNoQuery>
{
    public GetExceptionByLetterNoValidator(ITranslator translator)
    {
        RuleFor(q => q.LetterNo)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetExceptionByLetterNoQuery.LetterNo)]);
    }
}
