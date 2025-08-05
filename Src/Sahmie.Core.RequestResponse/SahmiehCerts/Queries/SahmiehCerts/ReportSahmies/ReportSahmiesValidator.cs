using FluentValidation;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Extensions;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.CreatePeriod;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.ReportSahmies;

public class ReportSahmiesValidator : AbstractValidator<ReportSahmiesQuery>
{
    public ReportSahmiesValidator(ITranslator translator)
    {
        RuleFor(q => q.NationalCode)
            .Must(StringMethodExtension.IsNationalCode)
            .When(q => q.NationalCode != null)
            .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_FORMAT_INCORRECT, nameof(NationalCode)]);
        
        RuleFor(q => q.PeriodTypeId) 
            .NotNull()
            .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(PeriodType)])
             .IsInEnum()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_VALID, nameof(ReportSahmiesQuery.PeriodTypeId)]);;

        //RuleFor(q => q.BirthDate)
        //    .NotEmpty()
        //    .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetSahmieBankStatusQuery.BirthDate)]);

    }
}
