using FluentValidation;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.UpdateSahmie
{
    public class UpdateSahmieValidator : AbstractValidator<UpdateSahmieCommand>
    {
        public UpdateSahmieValidator(ITranslator translator)
        {
            RuleFor(q => q.Id)
              .NotEmpty()
              .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.Id)]);

            RuleFor(q => q.PeriodId)
              .NotEmpty()
              .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.PeriodId)]);

            RuleFor(q => q.SubPeriodId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.SubPeriodId)]);

            RuleFor(q => q.SarfaslId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.SarfaslId)]);

            RuleFor(q => q.OrganSarfalId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.OrganSarfalId)]);

            RuleFor(q => q.Iban)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.Iban)]);

            RuleFor(q => q.Address)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.Address)]);

            RuleFor(q => q.SanadNumber)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.SanadNumber)]);

            RuleFor(q => q.FatherName)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.FatherName)]);

            RuleFor(q => q.FirstName)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.FirstName)]);

            RuleFor(q => q.LastName)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.LastName)]);

            RuleFor(q => q.PostalCode)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.PostalCode)]);

            RuleFor(q => q.BirthDate)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.BirthDate)]);

            RuleFor(q => q.CityDispatchId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.CityDispatchId)]);

            RuleFor(q => q.CityBirthPlaceId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.CityBirthPlaceId)]);

            RuleFor(q => q.Mobile)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.Mobile)]);

            RuleFor(q => q.NationalCode)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.NationalCode)]);

            RuleFor(q => q.IsRegisteredInKarevan)
             .NotNull()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.IsRegisteredInKarevan)]);

        }
    }
}
