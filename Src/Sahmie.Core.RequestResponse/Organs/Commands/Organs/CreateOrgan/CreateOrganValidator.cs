using FluentValidation;
using Maad.Utilities.Services.Localizations; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Organs.Commands.Organs.CreateOrgan
{
    public class CreateOrganValidator : AbstractValidator<CreateOrganCommand>
    {
        public CreateOrganValidator(ITranslator translator)
        {
            RuleFor(q => q.TypeOrganId)
              .NotEmpty()
              .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganCommand.TypeOrganId)]);
             
            RuleFor(q => q.Title)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganCommand.Title)]);

            RuleFor(q => q.IsWebService)
             .NotNull()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganCommand.IsWebService)]);

            RuleFor(q => q.Description)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganCommand.Description)]);

        }
    }
}
