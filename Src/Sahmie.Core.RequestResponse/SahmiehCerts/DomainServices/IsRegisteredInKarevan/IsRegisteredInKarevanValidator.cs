using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.IsRegisteredInKarevan
{
    public class IsRegisteredInKarevanValidator : AbstractValidator<IsRegisteredInKarevanCommand>
    {
        public IsRegisteredInKarevanValidator(ITranslator translator)
        {
            RuleFor(q => q.NationalCode)
              .NotEmpty()
              .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(IsRegisteredInKarevanCommand.NationalCode)]);
        }
    }
}
