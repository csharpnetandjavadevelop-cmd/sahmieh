using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Organs.Commands.Organs.DeleteOrgan;

public class DeleteOrganValidator : AbstractValidator<DeleteOrganCommand>
{
    public DeleteOrganValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(DeleteOrganCommand.Id)]);
    }
}
