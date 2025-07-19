using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;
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
            RuleFor(q => q.Id)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganCommand.Id)]);

            RuleFor(q => q.TypeOrganId)
              .NotEmpty()
              .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganCommand.TypeOrganId)]);

            RuleFor(q => q.Title)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganCommand.Title)]);

            RuleFor(q => q.IsWebService)
             .NotNull()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganCommand.IsWebService)]);

            RuleFor(q => q.Description)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganCommand.Description)]);

        }
    }
}
