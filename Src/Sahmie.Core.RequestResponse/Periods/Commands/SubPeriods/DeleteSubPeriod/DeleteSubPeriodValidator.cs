using CompletionInfo.Core.Domain.Common.Translators;
using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponce.Periods.Commands.SubPeriods.DeleteSubPeriod;

public class DeleteSubPeriodValidator : AbstractValidator<DeleteSubPeriodCommand>
{
    public DeleteSubPeriodValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(DeleteSubPeriodCommand.Id)]);
    }
}
