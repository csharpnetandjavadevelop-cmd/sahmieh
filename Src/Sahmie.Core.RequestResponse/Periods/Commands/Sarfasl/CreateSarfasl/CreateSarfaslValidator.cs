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

            RuleFor(q => q.PeriodId)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.PeriodId)])
          .GreaterThan(0)
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.PeriodId)]);

            RuleFor(q => q.SubPeriodId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.SubPeriodId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.SubPeriodId)]);

            RuleFor(q => q.OrganId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.OrganId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.OrganId)]);

            RuleFor(q => q.IsActive)
           .NotNull()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.IsActive)]);

            RuleFor(q => q.SahmiehCount)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.SahmiehCount)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.SahmiehCount)]);

            RuleFor(q => q.ManagerUser.Id)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.ManagerUser.Id)]);

            RuleFor(q => q.ManagerUser.FirstName)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.ManagerUser.FirstName)]);

            RuleFor(q => q.ManagerUser.LastName)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.ManagerUser.LastName)]);

            RuleFor(q => q.ManagerUser.NationalCode)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.ManagerUser.NationalCode)]);
           
            RuleFor(q => q.ManagerUser.MobileNo)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.ManagerUser.MobileNo)]);

            RuleFor(q => q.TypeRegistry)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.TypeRegistry)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.TypeRegistry)]);

           // RuleFor(q => q.NotDispatchYears)
           //.NotEmpty()
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.NotDispatchYears)])
           //.GreaterThan(0)
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.NotDispatchYears)]);

            RuleFor(q => q.IsFollowParent)
           .NotNull()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSarfaslCommand.IsFollowParent)]);

        }
    }
}
