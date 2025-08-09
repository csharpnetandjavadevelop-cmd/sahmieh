using FluentValidation;
using Maad.Utilities.Extentions;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Domain.Common.Extensions;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using SingelWindow.CompletionInfo.GrpcClientService.protos.CompletionInfoUmrah;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie
{
    public class CreateSahmieValidator : AbstractValidator<CreateSahmieCommand>
    {
        public CreateSahmieValidator(ITranslator translator)
        {
            //RuleFor(q => q.PeriodId)
            //  .NotEmpty()
            //  .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.PeriodId)]);

            //RuleFor(q => q.SubPeriodId)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.SubPeriodId)]);

            RuleFor(q => q.SarfaslId)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.SarfaslId)])
                .GreaterThan(0)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_MIN_VALUE,
                                        nameof(CreateSahmieCommand.SarfaslId), "0"]);

            //RuleFor(q => q.OrganSarfalId)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.OrganSarfalId)]);

            //RuleFor(q => q.Iban)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.Iban)]);

            //RuleFor(q => q.Address)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.Address)]);

            //RuleFor(q => q.SanadNumber)
            // .NotEmpty()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.SanadNumber)]);

            #region FirstName

            RuleFor(c => c.FirstName)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.FirstName)])
                .Length(FullName.MIN_LENGTH, FullName.MAX_LENGTH)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_STRING_LENGTH_BETWEEN,
                                        nameof(CreateSahmieCommand.FirstName),
                                        FullName.MIN_LENGTH.ToString(),
                                        FullName.MAX_LENGTH.ToString()]);

            #endregion FirstName

            #region LastName

            RuleFor(c => c.LastName)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.LastName)])
                .Length(FullName.MIN_LENGTH, FullName.MAX_LENGTH)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_STRING_LENGTH_BETWEEN,
                                        nameof(CreateSahmieCommand.LastName),
                                        FullName.MIN_LENGTH.ToString(),
                                        FullName.MAX_LENGTH.ToString()]);

            #endregion LastName

            #region FatherName

            RuleFor(c => c.FatherName)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.FatherName)])
                .Length(FullName.MIN_LENGTH, FullName.MAX_LENGTH)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_STRING_LENGTH_BETWEEN,
                                        nameof(CreateSahmieCommand.FatherName),
                                        FullName.MIN_LENGTH.ToString(),
                                        FullName.MAX_LENGTH.ToString()]);

            #endregion FatherName
            #region BirthDate

            RuleFor(c => c.BirthDate)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.BirthDate)])
                .LessThan(DateTime.Now.Date)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE,
                                        nameof(CreateSahmieCommand.BirthDate),
                                        DateTime.Now.Date.ToString()]);

            #endregion BirthDate


            RuleFor(q => q.PostalCode)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.PostalCode)]);




            #region CityDispatchId

            RuleFor(c => c.CityDispatchId)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.CityBirthPlaceId)])
                .GreaterThan(0)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_MIN_VALUE,
                                        nameof(CreateSahmieCommand.CityBirthPlaceId), "0"]);

            #endregion CityBirthPlaceId


            #region CityBirthPlaceId

            RuleFor(c => c.CityBirthPlaceId)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.CityBirthPlaceId)])
                .GreaterThan(0)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_MIN_VALUE,
                                        nameof(CreateSahmieCommand.CityBirthPlaceId), "0"]);

            #endregion CityBirthPlaceId
            #region MobileNumber

            RuleFor(c => c.MobileNumber)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.MobileNumber)])
                .Must(Mobile.IsMobileNumber)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_FORMAT_INCORRECT,
                                        nameof(CreateSahmieCommand.MobileNumber)]);

            #endregion MobileNumber



            #region NationalCode
            RuleFor(c => c.NationalCode)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.NationalCode)])
                .Must(StringMethodExtension.IsNationalCode)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_FORMAT_INCORRECT,
                                        nameof(CreateSahmieCommand.NationalCode)]);
            #endregion

            #region Sex
            RuleFor(c => c.Sex)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.Sex)])
                .IsInEnum()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID,
                                        nameof(CreateSahmieCommand.Sex)]);
            #endregion

            #region MaritalStatus
            RuleFor(c => c.MaritalStatus)
                .NotEmpty()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY,
                                        nameof(CreateSahmieCommand.MaritalStatus)])
                .IsInEnum()
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID,
                                        nameof(CreateSahmieCommand.MaritalStatus)]);
            #endregion


            //RuleFor(q => q.IsRegisteredInKarevan)
            // .NotNull()
            // .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.IsRegisteredInKarevan)]);

            RuleFor(q => q.JobId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.JobId)])
            .GreaterThan(0)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_MIN_VALUE,
                                        nameof(CreateSahmieCommand.JobId), "0"]);

            RuleFor(q => q.EducationId)
             .NotEmpty()
             .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(CreateSahmieCommand.EducationId)])
             .GreaterThan(0)
                .WithMessage(translator[TranslatorKeys.VALIDATION_ERROR_MIN_VALUE,
                                        nameof(CreateSahmieCommand.EducationId), "0"]);

        }
    }
}
