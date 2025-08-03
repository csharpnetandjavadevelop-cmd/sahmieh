using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.IsNotRegisteredInKarevan
{
    public class IsNotRegisteredInKarevanValidator : AbstractValidator<IsNotRegisteredInKarevanCommand>
    {
        public IsNotRegisteredInKarevanValidator(ITranslator translator)
        {
            RuleFor(q => q.NationalCode)
              .NotEmpty()
              .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(IsNotRegisteredInKarevanCommand.NationalCode)]);
        }
    }
}
