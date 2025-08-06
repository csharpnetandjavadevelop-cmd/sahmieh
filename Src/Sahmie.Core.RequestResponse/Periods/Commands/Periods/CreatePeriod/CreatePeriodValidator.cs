using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Microsoft.IdentityModel.Tokens;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.UpdatePeriod;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Periods.CreatePeriod
{
    public class CreatePeriodValidator : AbstractValidator<CreatePeriodCommand>
    {
        public CreatePeriodValidator(ITranslator translator)
        {
            RuleFor(q => q.FromDate)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.FromDate)])
             .Must(IsValidDate)
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(CreatePeriodCommand.FromDate)]);

            RuleFor(q => q.Title)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.Title)]);

            RuleFor(q => q.ToDate)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.ToDate)])
             .Must(IsValidDate)
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(CreatePeriodCommand.ToDate)]);

            RuleFor(q => q.Type)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.Type)])
             .IsInEnum()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(CreatePeriodCommand.Type)]);

            RuleFor(q => q)
             .Must(q => q.FromDate <= q.ToDate)
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(CreatePeriodCommand.ToDate)]);
        }

        private bool IsValidDate(DateTime date)
        {
            return date > SqlDateTime.MinValue.Value && date < SqlDateTime.MaxValue.Value;
        }
    }
}
