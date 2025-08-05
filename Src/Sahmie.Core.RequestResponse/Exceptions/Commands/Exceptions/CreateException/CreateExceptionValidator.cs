using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Extensions;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.Users.Commands.Users.CreateUser;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetSabteAhval;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.CreateException
{
    public class CreateExceptionValidator : AbstractValidator<CreateExceptionCommand>
    {
        public CreateExceptionValidator(ITranslator translator)
        {
            #region NationalCode
            RuleFor(c => c.NationalCode)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateExceptionCommand.NationalCode)])
                .Must(StringMethodExtension.IsNationalCode)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_FORMAT_INCORRECT,
                                        nameof(CreateExceptionCommand.NationalCode)]);
            #endregion

            RuleFor(q => q.BirthDate)
           .NotEmpty()
           .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateExceptionCommand.BirthDate)])
           .NotNull()
           .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_NULL, nameof(CreateExceptionCommand.BirthDate)]);

            RuleFor(q => q.LetterNo)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateExceptionCommand.LetterNo)]);


            RuleFor(q => q.Description)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateExceptionCommand.Description)]);

            RuleFor(q => q.LetterNo)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateExceptionCommand.LetterNo)]);
            
            RuleFor(q => q.Type)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateExceptionCommand.Type)])
             .IsInEnum()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(CreateExceptionCommand.Type)]);

             RuleFor(q => q.Year)
             .NotEmpty()
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateExceptionCommand.Year)])
             .GreaterThan(0)
             .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateExceptionCommand.Year)]);
            
        }
    }
}
