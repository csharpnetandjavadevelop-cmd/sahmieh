using FluentValidation;
using Maad.Utilities.Services.Localizations; 
using System;
using System.Collections.Generic;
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
              .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.FromDate)]);

            RuleFor(q => q.Title)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.Title)]);

            RuleFor(q => q.ToDate)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.ToDate)]);

            RuleFor(q => q.Type)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.Type)])
             .IsInEnum()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(CreatePeriodCommand.Type)]);

        }
    }
}
