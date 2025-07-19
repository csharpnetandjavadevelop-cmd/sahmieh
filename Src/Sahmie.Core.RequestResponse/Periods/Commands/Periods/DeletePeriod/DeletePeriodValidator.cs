using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Commands.Periods.DeletePeriod;

public class DeletePeriodValidator : AbstractValidator<DeletePeriodCommand>
{
    public DeletePeriodValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(DeletePeriodCommand.Id)]);
    }
}
