using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsDropDown;

public class GetSubPeriodsDropDownValidator : AbstractValidator<GetSubPeriodsDropDownQuery>
{
    public GetSubPeriodsDropDownValidator(ITranslator translator)
    {
        RuleFor(q => q.PeriodId)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetSubPeriodsDropDownQuery.PeriodId)]);
    }
}
