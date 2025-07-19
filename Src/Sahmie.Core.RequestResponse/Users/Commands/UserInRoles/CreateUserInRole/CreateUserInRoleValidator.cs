using FluentValidation;
using Maad.Utilities.Services.Localizations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.Users.Commands.UserInRoles.CreateUserInRole
{
    public class CreateUserInRoleValidator : AbstractValidator<CreateUserInRoleCommand>
    {
        public CreateUserInRoleValidator(ITranslator translator)
        {
            RuleFor(q => q.UserId)
              .NotEmpty()
              .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateUserInRoleCommand.UserId)]);

            RuleFor(q => q.RoleId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateUserInRoleCommand.RoleId)]);

        }
    }
}
