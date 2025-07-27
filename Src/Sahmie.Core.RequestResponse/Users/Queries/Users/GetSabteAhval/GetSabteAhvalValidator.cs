using FluentValidation;
using Maad.Utilities.Services.Localizations;
namespace Sahmie.Core.RequestResponse.Users.Queries.Users.GetSabteAhval;

public class GetSabteAhvalValidator : AbstractValidator<GetSabteAhvalQuery>
{
    public GetSabteAhvalValidator(ITranslator translator)
    {
        RuleFor(q => q.NationalCode)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetSabteAhvalQuery.NationalCode)])
           .NotNull()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_NULL, nameof(GetSabteAhvalQuery.NationalCode)]);
        
        RuleFor(q => q.BirthDate)
           .NotEmpty()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetSabteAhvalQuery.BirthDate)])
           .NotNull()
           .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_NULL, nameof(GetSabteAhvalQuery.BirthDate)]);

    }
}
