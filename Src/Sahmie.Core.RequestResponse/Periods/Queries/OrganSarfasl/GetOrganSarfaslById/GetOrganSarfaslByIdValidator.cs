using FluentValidation;
using Maad.Utilities.Services.Localizations; 

namespace Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;

public class GetOrganSarfaslByIdValidator : AbstractValidator<GetOrganSarfaslByIdQuery>
{
    public GetOrganSarfaslByIdValidator(ITranslator translator)
    {
        RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetOrganSarfaslByIdQuery.Id)]);
    }
}
