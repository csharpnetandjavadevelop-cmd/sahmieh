using FluentValidation;
using Maad.Utilities.Services.Localizations;  

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;

public class GetSahmieByIdValidator : AbstractValidator<GetSahmieByIdQuery>
{
    public GetSahmieByIdValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetSahmieByIdQuery.Id)]);
    }
}
