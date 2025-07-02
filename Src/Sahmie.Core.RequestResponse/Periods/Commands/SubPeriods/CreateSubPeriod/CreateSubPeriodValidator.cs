using CompletionInfo.Core.Domain.Common.Translators;
using FluentValidation;
using Maad.Utilities.Services.Localizations;

namespace Sahmie.Core.RequestResponce.Periods.Commands.SubPeriods.CreateSubPeriod
{
    public class CreateSubPeriodValidator : AbstractValidator<CreateSubPeriodCommand>
    {
        public CreateSubPeriodValidator(ITranslator translator)
        {
            RuleFor(q => q.Title)
           .NotEmpty()
           .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSubPeriodCommand.Title)])
           .MaximumLength(500)
           .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(CreateSubPeriodCommand.Title), "500"]);

        }
    }
}
