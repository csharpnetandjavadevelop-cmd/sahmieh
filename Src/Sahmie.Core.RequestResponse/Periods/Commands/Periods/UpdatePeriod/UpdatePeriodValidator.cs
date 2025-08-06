using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.Periods.Commands.SubPeriods.CreateSubPeriod;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Periods.UpdatePeriod
{
    public class UpdatePeriodValidator : AbstractValidator<UpdatePeriodCommand>
    {
        public UpdatePeriodValidator(ITranslator translator)
        {
            RuleFor(q => q.Id)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdatePeriodCommand.Id)])
             .GreaterThan(0)
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdatePeriodCommand.Id)]);

            RuleFor(q => q.FromDate)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdatePeriodCommand.FromDate)])
            .Must(IsValidDate)
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(UpdatePeriodCommand.FromDate)]);

            RuleFor(q => q.Title)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdatePeriodCommand.Title)]);

            RuleFor(q => q.ToDate)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdatePeriodCommand.ToDate)])
             .Must(IsValidDate)
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(UpdatePeriodCommand.ToDate)]);

            RuleFor(q => q.Type)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdatePeriodCommand.Type)]);

            RuleFor(q => q)
              .Must(q => q.FromDate <= q.ToDate)
              .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(UpdatePeriodCommand.ToDate)]);
        }

        private bool IsValidDate(DateTime date)
        {
            return date > SqlDateTime.MinValue.Value && date < SqlDateTime.MaxValue.Value;
        }
    }
}
