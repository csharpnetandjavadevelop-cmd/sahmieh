using CompletionInfo.Core.Domain.Common.Translators;
using FluentValidation;
using Maad.Utilities.Services.Localizations;

namespace Sahmie.Core.RequestResponce.Periods.Commands.SubPeriods.UpdateSubPeriod
{
    public class UpdateSubPeriodValidator : AbstractValidator<UpdateSubPeriodCommand>
    {
        public UpdateSubPeriodValidator(ITranslator translator)
        {
            RuleFor(q => q.Id)
               .NotEmpty()
               .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSubPeriodCommand.Id)]);

            RuleFor(q => q.Title)
            .NotEmpty()
            .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSubPeriodCommand.Title)])
            .MaximumLength(500)
            .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(UpdateSubPeriodCommand.Title), "500"]);

        }

    }
}
