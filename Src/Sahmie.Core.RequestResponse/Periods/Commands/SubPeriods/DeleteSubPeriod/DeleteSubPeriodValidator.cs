using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.DeleteSubPeriod;

public class DeleteSubPeriodValidator : AbstractValidator<DeleteSubPeriodCommand>
{
    public DeleteSubPeriodValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(DeleteSubPeriodCommand.Id)]);
    }
}
