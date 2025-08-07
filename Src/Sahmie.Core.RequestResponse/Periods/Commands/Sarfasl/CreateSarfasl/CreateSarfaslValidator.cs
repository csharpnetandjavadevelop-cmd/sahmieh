using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl
{
    public class CreateSarfaslValidator : AbstractValidator<CreateSarfaslCommand>
    {
        public CreateSarfaslValidator(ITranslator translator)
        {
            RuleFor(q => q.Title)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.SarfaslTitle])
           .MaximumLength(500)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, TranslatorKeys.SarfaslTitle, "500"]);

            RuleFor(q => q.PeriodId)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.PeriodId])
          .GreaterThan(0)
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.PeriodId]);

            RuleFor(q => q.SubPeriodId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.SubPeriodId])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.SubPeriodId]);

            RuleFor(q => q.OrganId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.OrganId])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.OrganId]);

            RuleFor(q => q.IsActive)
           .NotNull()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.IsActive]);

            RuleFor(q => q.SahmiehCount)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.SarfaslSahmiehCount])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.SarfaslSahmiehCount]);

            RuleFor(q => q.ManagerUser.Id)
           .NotNull()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.ManagerUserId]);

            RuleFor(q => q.ManagerUser.FirstName)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.ManagerUserFirstName]);

            RuleFor(q => q.ManagerUser.LastName)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.ManagerUserLastName]);

            RuleFor(q => q.ManagerUser.NationalCode)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.ManagerUserNationalCode]);
           
            RuleFor(q => q.ManagerUser.MobileNo)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.ManagerUserMobileNo]);

            RuleFor(q => q.TypeRegistry)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.TypeRegistry])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.TypeRegistry]);

           // RuleFor(q => q.NotDispatchYears)
           //.NotEmpty()
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.NotDispatchYears)])
           //.GreaterThan(0)
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.NotDispatchYears)]);

            RuleFor(q => q.IsFollowParent)
           .NotNull()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.IsFollowParent]);

        }
    }
}
