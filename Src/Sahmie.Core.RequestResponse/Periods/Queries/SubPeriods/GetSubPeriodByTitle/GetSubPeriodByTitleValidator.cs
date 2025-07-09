using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodByTitle;

public class GetSubPeriodByTitleValidator : AbstractValidator<GetSubPeriodByTitleQuery>
{
    public GetSubPeriodByTitleValidator(ITranslator translator)
    {
        RuleFor(q => q.Title)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetSubPeriodByTitleQuery.Title)]);
    }
}
