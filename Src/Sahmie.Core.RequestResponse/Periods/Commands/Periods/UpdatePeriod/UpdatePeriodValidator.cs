using FluentValidation;
using Maad.Utilities.Services.Localizations; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Periods.UpdatePeriod
{
    public class UpdatePeriodValidator : AbstractValidator<UpdatePeriodCommand>
    {
        public UpdatePeriodValidator(ITranslator translator)
        {
            RuleFor(q => q.FromDate)
              .NotEmpty()
              .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdatePeriodCommand.FromDate)]);

            RuleFor(q => q.Title)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdatePeriodCommand.Title)]);

            RuleFor(q => q.ToDate)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdatePeriodCommand.ToDate)]);

            RuleFor(q => q.Type)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdatePeriodCommand.Type)]);

        }
    }
}
