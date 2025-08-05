using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.CreateException;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.UpdateException
{
    public class UpdateExceptionValidator : AbstractValidator<UpdateExceptionCommand>
    {
        public UpdateExceptionValidator(ITranslator translator)
        {
            RuleFor(q => q.Id)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateExceptionCommand.Id)]);
             
            RuleFor(q => q.LetterNo)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateExceptionCommand.LetterNo)]);


            RuleFor(q => q.Description)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateExceptionCommand.Description)]);

        }
    }
}
