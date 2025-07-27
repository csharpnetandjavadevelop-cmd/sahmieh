using FluentValidation;
using Maad.Utilities.Services.Localizations; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Users.Commands.Users.CreateUser
{
    public class CreateUserValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserValidator(ITranslator translator)
        {
            RuleFor(q => q.FirstName)
              .NotEmpty()
              .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateUserCommand.FirstName)]);
            
            RuleFor(q => q.LastName)
              .NotEmpty()
              .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateUserCommand.LastName)]);

            RuleFor(q => q.OrganId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateUserCommand.OrganId)]);

            RuleFor(q => q.NationalCode)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateUserCommand.NationalCode)]);

            RuleFor(q => q.ManegmentPanelUserId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateUserCommand.ManegmentPanelUserId)]);

            RuleFor(q => q.ProvinceId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateUserCommand.ProvinceId)]);

            RuleFor(q => q.MobileNo)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateUserCommand.MobileNo)]);
        }
    }
}
