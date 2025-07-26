using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.DeleteSahmie;

public class DeleteSahmieValidator : AbstractValidator<DeleteSahmieCommand>
{
    public DeleteSahmieValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(DeleteSahmieCommand.Id)]);
    }
}
