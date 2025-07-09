using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslByTitle;

public class GetSarfaslByTitleValidator : AbstractValidator<GetSarfaslByTitleQuery>
{
    public GetSarfaslByTitleValidator(ITranslator translator)
    {
        RuleFor(q => q.Title)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetSarfaslByTitleQuery.Title)]);
    }
}
