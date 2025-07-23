using FluentValidation;
using Maad.Utilities.Services.Localizations;

namespace Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.UpdateSarfasl
{
    public class UpdateSarfaslValidator : AbstractValidator<UpdateSarfaslCommand>
    {
        public UpdateSarfaslValidator(ITranslator translator)
        {
            RuleFor(q => q.Id)
         .NotEmpty()
         .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.Id)])
         .GreaterThan(0)
         .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.Id)]);

            RuleFor(q => q.Title)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.Title)])
           .MaximumLength(500)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_MAX_LENGTH, nameof(UpdateSarfaslCommand.Title), "500"]);

            RuleFor(q => q.PeriodId)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.PeriodId)])
          .GreaterThan(0)
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.PeriodId)]);

            RuleFor(q => q.SubPeriodId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.SubPeriodId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.SubPeriodId)]);

            RuleFor(q => q.OrganId)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.OrganId)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.OrganId)]);

            RuleFor(q => q.IsActive)
           .NotNull()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.IsActive)]);

            RuleFor(q => q.SahmiehCount)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.SahmiehCount)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.SahmiehCount)]);

            RuleFor(q => q.ManagerUser.Id)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.ManagerUser.Id)]);

            RuleFor(q => q.ManagerUser.FirstName)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.ManagerUser.FirstName)]);

            RuleFor(q => q.ManagerUser.LastName)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.ManagerUser.LastName)]);

            RuleFor(q => q.ManagerUser.NationalCode)
          .NotEmpty()
          .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.ManagerUser.NationalCode)]);

            RuleFor(q => q.ManagerUser.MobileNo)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.ManagerUser.MobileNo)]);

            RuleFor(q => q.TypeRegistry)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.TypeRegistry)])
           .GreaterThan(0)
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.TypeRegistry)]);

           // RuleFor(q => q.NotDispatchYears)
           //.NotEmpty()
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.NotDispatchYears)])
           //.GreaterThan(0)
           //.WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.NotDispatchYears)]);

            RuleFor(q => q.IsFollowParent)
           .NotNull()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSarfaslCommand.IsFollowParent)]);


        }

    }
}
