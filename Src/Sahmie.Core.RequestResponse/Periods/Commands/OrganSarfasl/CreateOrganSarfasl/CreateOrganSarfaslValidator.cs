using FluentValidation;
using Maad.Utilities.Services.Localizations;

namespace Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl
{
    public class CreateOrganSarfaslValidator : AbstractValidator<CreateOrganSarfaslCommand>
    {
        public CreateOrganSarfaslValidator(ITranslator translator)
        {
            RuleFor(q => q.ProvinceId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.ProvinceId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.ProvinceId)]);

           // RuleFor(q => q.SubPeriodId)
           //.NotEmpty()
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.SubPeriodId)])
           //.GreaterThan(0)
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.SubPeriodId)]);

           // RuleFor(q => q.PeriodId)
           //.NotEmpty()
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.PeriodId)])
           //.GreaterThan(0)
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.PeriodId)]);

            RuleFor(q => q.SarfaslId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.SarfaslId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.SarfaslId)]);

            RuleFor(q => q.SahmiehCount)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.SahmiehCount)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.SahmiehCount)]);

            RuleFor(q => q.ManagerUser.Id)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.ManagerUser.Id)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.ManagerUser.Id)]);

            RuleFor(q => q.ManagerUser.MobileNo)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.ManagerUser.MobileNo)]);

           // RuleFor(q => q.OrganId)
           //.NotEmpty()
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.OrganId)])
           //.GreaterThan(0)
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateOrganSarfaslCommand.OrganId)]);

        }
    }
}
