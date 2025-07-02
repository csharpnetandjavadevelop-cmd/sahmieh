using CompletionInfo.Core.Domain.Common.Translators;
using FluentValidation;
using Maad.Utilities.Services.Localizations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Organs.Commands.Organs.UpdateOrgan
{
    public class UpdateOrganValidator : AbstractValidator<UpdateOrganCommand>
    {
        public UpdateOrganValidator(ITranslator translator)
        {
            RuleFor(q => q.TypeOrgan)
              .NotEmpty()
              .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganCommand.TypeOrgan)]);

            RuleFor(q => q.Title)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganCommand.Title)]);

            RuleFor(q => q.IsWebService)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganCommand.IsWebService)]);

            RuleFor(q => q.Description)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganCommand.Description)]);

        }
    }
}
