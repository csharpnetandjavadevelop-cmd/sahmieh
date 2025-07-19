using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Users.Commands.Users.UpdateUser
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserValidator(ITranslator translator)
        {
            //RuleFor(q => q.TypeOrgan)
            //  .NotEmpty()
            //  .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateUserCommand.TypeOrgan)]);

            //RuleFor(q => q.Title)
            // .NotEmpty()
            // .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateUserCommand.Title)]);

            //RuleFor(q => q.IsWebService)
            // .NotEmpty()
            // .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateUserCommand.IsWebService)]);

            //RuleFor(q => q.Description)
            // .NotEmpty()
            // .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateUserCommand.Description)]);

        }
    }
}
