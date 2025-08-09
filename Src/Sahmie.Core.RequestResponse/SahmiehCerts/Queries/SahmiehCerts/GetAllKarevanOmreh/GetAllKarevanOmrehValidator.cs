using FluentValidation;
using Maad.Utilities.Services.Localizations;  

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetAllKarevanOmreh;

public class GetAllKarevanOmrehValidator : AbstractValidator<GetAllKarevanOmrehQuery>
{
    public GetAllKarevanOmrehValidator(ITranslator translator)
    {
        RuleFor(q => q.ProvinceId)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetAllKarevanOmrehQuery.ProvinceId)]);
    }
}
