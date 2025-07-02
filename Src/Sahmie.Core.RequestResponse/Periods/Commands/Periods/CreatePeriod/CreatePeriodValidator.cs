using CompletionInfo.Core.Domain.Common.Translators;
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
            RuleFor(q => q.TypeOrgan)
              .NotEmpty()
              .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.TypeOrgan)]);

            RuleFor(q => q.Title)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.Title)]);

            RuleFor(q => q.IsWebService)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.IsWebService)]);

            RuleFor(q => q.Description)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreatePeriodCommand.Description)]);

        }
    }
}
