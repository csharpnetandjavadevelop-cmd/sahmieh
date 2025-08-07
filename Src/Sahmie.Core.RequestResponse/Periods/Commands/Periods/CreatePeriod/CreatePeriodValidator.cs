using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;
using System.Data.SqlTypes;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Periods.CreatePeriod
{
    public class CreatePeriodValidator : AbstractValidator<CreatePeriodCommand>
    {
        public CreatePeriodValidator(ITranslator translator)
        {
            RuleFor(q => q.FromDate)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.PeriodFromDate])
             .Must(IsValidDate)
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.PeriodFromDate]);

            RuleFor(q => q.Title)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.PeriodTitle]);

            RuleFor(q => q.ToDate)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.PeriodToDate])
             .Must(IsValidDate)
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.PeriodToDate]);

            RuleFor(q => q.Type)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.PeriodType])
             .IsInEnum()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.PeriodType]);

            RuleFor(q => q)
             .Must(q => q.FromDate <= q.ToDate)
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.PeriodToDate]);
        }

        private bool IsValidDate(DateTime date)
        {
            return date > SqlDateTime.MinValue.Value && date < SqlDateTime.MaxValue.Value;
        }
    }
}
