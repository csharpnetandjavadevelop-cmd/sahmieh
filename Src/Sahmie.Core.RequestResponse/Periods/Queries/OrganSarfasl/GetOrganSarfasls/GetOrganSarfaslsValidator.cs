using FluentValidation;
using Maad.Utilities.Services.Localizations;

namespace Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls;

public class GetOrganSarfaslsValidator : AbstractValidator<GetOrganSarfaslsQuery>
{
    public GetOrganSarfaslsValidator(ITranslator translator)
    {
        RuleFor(q => q.OrganId)
            .NotEmpty()
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetOrganSarfaslsQuery.OrganId)])
            .GreaterThan(0)
            .WithMessage(translator[Domain.Common.Translators.TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, nameof(GetOrganSarfaslsQuery.OrganId)]); ;
    }
}
