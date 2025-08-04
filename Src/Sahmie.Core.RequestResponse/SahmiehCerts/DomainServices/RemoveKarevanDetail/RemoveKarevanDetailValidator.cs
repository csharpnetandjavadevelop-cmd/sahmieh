using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.RemoveKarevanDetail
{
    public class RemoveKarevanDetailValidator : AbstractValidator<RemoveKarevanDetailCommand>
    {
        public RemoveKarevanDetailValidator(ITranslator translator)
        {
            RuleFor(q => q.NationalCode)
              .NotEmpty()
              .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(RemoveKarevanDetailCommand.NationalCode)]);
            
            RuleFor(q => q.InviteNo)
              .NotEmpty()
              .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(RemoveKarevanDetailCommand.InviteNo)]);

        }
    }
}
