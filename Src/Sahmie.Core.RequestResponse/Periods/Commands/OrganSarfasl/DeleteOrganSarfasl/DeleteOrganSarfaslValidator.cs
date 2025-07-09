using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.DeleteOrganSarfasl;

public class DeleteOrganSarfaslValidator : AbstractValidator<DeleteOrganSarfaslCommand>
{
    public DeleteOrganSarfaslValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(DeleteOrganSarfaslCommand.Id)]);
    }
}
