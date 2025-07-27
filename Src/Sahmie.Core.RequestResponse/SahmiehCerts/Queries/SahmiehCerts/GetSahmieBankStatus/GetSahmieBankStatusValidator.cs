using FluentValidation;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Extensions;
using Sahmie.Core.Domain.Common.Translators;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieBankStatus;

public class GetSahmieBankStatusValidator : AbstractValidator<GetSahmieBankStatusQuery>
{
    public GetSahmieBankStatusValidator(ITranslator translator)
    {
        RuleFor(q => q.NationalCode)
            .NotEmpty()
            .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetSahmieBankStatusQuery.NationalCode)])
            .Must(StringMethodExtension.IsNationalCode)
            .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_FORMAT_INCORRECT, nameof(NationalCode)]);

        //RuleFor(q => q.BirthDate)
        //    .NotEmpty()
        //    .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetSahmieBankStatusQuery.BirthDate)]);

    }
}
