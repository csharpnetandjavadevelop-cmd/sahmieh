using FluentValidation;
using Maad.Utilities.Services.Localizations;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.DeleteSarfasl;

public class DeleteSarfaslValidator : AbstractValidator<DeleteSarfaslCommand>
{
    public DeleteSarfaslValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(DeleteSarfaslCommand.Id)]);

        RuleFor(q => q.SubPeriodId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(DeleteSarfaslCommand.SubPeriodId)]);

        RuleFor(q => q.PeriodId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(DeleteSarfaslCommand.PeriodId)]);
    }
}
