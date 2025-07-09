using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.UpdateSarfasl
{
    public class UpdateSarfaslValidator : AbstractValidator<UpdateSarfaslCommand>
    {
        public UpdateSarfaslValidator(ITranslator translator)
        {
            RuleFor(q => q.OrganId)
               .NotEmpty()
               .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.OrganId)]);

            RuleFor(q => q.Title)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.Title)])
            .MaximumLength(500)
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(UpdateSarfaslCommand.Title), "500"]);

        }

    }
}
