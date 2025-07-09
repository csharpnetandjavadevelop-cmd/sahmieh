using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.UpdateOrganSarfasl
{
    public class UpdateOrganSarfaslValidator : AbstractValidator<UpdateOrganSarfaslCommand>
    {
        public UpdateOrganSarfaslValidator(ITranslator translator)
        {
            RuleFor(q => q.Id)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.Id)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.Id)]);

            RuleFor(q => q.ProvinceId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.ProvinceId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.ProvinceId)]);

            RuleFor(q => q.SubPeriodId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.SubPeriodId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.SubPeriodId)]);

            RuleFor(q => q.PeriodId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.PeriodId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.PeriodId)]);

            RuleFor(q => q.SarfaslId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.SarfaslId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.SarfaslId)]);

            RuleFor(q => q.SahmiehCount)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.SahmiehCount)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.SahmiehCount)]);

            RuleFor(q => q.ManagerUserId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.ManagerUserId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.ManagerUserId)]);

            RuleFor(q => q.OrganId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.OrganId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateOrganSarfaslCommand.OrganId)]);

        }

    }
}
