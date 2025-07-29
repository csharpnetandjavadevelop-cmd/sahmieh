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

            //RuleFor(q => q.PeriodId)
            //  .NotEmpty()
            //  .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.PeriodId)]);

            //RuleFor(q => q.SubPeriodId)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.SubPeriodId)]);

            RuleFor(q => q.SarfaslId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.SarfaslId)]);

            //RuleFor(q => q.OrganSarfalId)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.OrganSarfalId)]);

            //RuleFor(q => q.Iban)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.Iban)]);

            //RuleFor(q => q.Address)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.Address)]);

            //RuleFor(q => q.SanadNumber)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.SanadNumber)]);

            //RuleFor(q => q.FatherName)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.FatherName)]);

            //RuleFor(q => q.FirstName)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.FirstName)]);

            //RuleFor(q => q.LastName)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.LastName)]);

            RuleFor(q => q.PostalCode)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.PostalCode)]);

            //RuleFor(q => q.BirthDate)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.BirthDate)]);

            RuleFor(q => q.CityDispatchId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.CityDispatchId)]);

            RuleFor(q => q.CityBirthPlaceId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.CityBirthPlaceId)]);

            //RuleFor(q => q.Mobile)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.Mobile)]);

            //RuleFor(q => q.NationalCode)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.NationalCode)]);

            //RuleFor(q => q.IsRegisteredInKarevan)
            // .NotNull()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(UpdateSahmieCommand.IsRegisteredInKarevan)]);

        }
    }
}
