using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;

public class GetSubPeriodByIdValidator : AbstractValidator<GetSubPeriodByIdQuery>
{
    public GetSubPeriodByIdValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetSubPeriodByIdQuery.Id)]);
    }
}
