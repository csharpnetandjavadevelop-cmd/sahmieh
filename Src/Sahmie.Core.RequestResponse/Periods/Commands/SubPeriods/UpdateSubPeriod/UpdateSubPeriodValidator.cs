using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;

namespace Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.UpdateSubPeriod
{
    public class UpdateSubPeriodValidator : AbstractValidator<UpdateSubPeriodCommand>
    {
        public UpdateSubPeriodValidator(ITranslator translator)
        {
            RuleFor(q => q.Id)
               .NotEmpty()
               .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSubPeriodCommand.Id)]);

            RuleFor(q => q.Title)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSubPeriodCommand.Title)])
            .MaximumLength(500)
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(UpdateSubPeriodCommand.Title), "500"]);

            RuleFor(q => q.FromDate)
                    .Must(BeValid)
                    .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(UpdateSubPeriodCommand.FromDate)]);

            RuleFor(q => q.ToDate)
                .Must(BeValid)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(UpdateSubPeriodCommand.ToDate)]);

            RuleFor(q => q)
                .Must(q => q.FromDate <= q.ToDate)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(UpdateSubPeriodCommand.ToDate)]);
        }

        private bool BeValid(DateTime date)
        {
            return date > (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue &&
                   date < (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

        }

    }
}
