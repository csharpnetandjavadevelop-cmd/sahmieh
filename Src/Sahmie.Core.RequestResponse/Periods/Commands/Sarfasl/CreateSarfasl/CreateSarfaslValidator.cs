using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl
{
    public class CreateSarfaslValidator : AbstractValidator<CreateSarfaslCommand>
    {
        public CreateSarfaslValidator(ITranslator translator)
        {
            RuleFor(q => q.Title)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.Title)])
           .MaximumLength(500)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(CreateSarfaslCommand.Title), "500"]);

        }
    }
}
