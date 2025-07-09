using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodByTitle;

public class GetPeriodByTitleValidator : AbstractValidator<GetPeriodByTitleQuery>
{
    public GetPeriodByTitleValidator(ITranslator translator)
    {
        RuleFor(q => q.Title)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetPeriodByTitleQuery.Title)]);
    }
}
