using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodById;

public class GetPeriodByIdValidator : AbstractValidator<GetPeriodByIdQuery>
{
    public GetPeriodByIdValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetPeriodByIdQuery.Id)]);
    }
}
