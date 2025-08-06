using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;

namespace Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.CreateSubPeriod
{
    public class CreateSubPeriodValidator : AbstractValidator<CreateSubPeriodCommand>
    {
        public CreateSubPeriodValidator(ITranslator translator)
        {
            RuleFor(q => q.Title)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSubPeriodCommand.Title)])
           .MaximumLength(500)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(CreateSubPeriodCommand.Title), "500"]);

            RuleFor(q => q.FromDate)
                .Must(BeValid)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(CreateSubPeriodCommand.FromDate)]);

            RuleFor(q => q.ToDate)
                .Must(BeValid)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(CreateSubPeriodCommand.ToDate)]);

            RuleFor(q => q)
                .Must(q => q.FromDate <= q.ToDate)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(CreateSubPeriodCommand.ToDate)]);
        }

        private bool BeValid(DateTime date)
        {
            return date > (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue &&
                   date < (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

        }
    }
}
