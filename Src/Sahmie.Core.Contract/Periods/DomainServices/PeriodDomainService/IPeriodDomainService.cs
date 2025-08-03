using Maad.Core.Domain.Data;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.SahmiehCerts.Entities;
using Sahmie.Core.RequestResponse.Periods.Commands.OrganSarfasl.CreateOrganSarfasl;
using Sahmie.Core.RequestResponse.Periods.Commands.Sarfasl.CreateSarfasl;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.GetSahmiesByNationalCode;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.IsNotRegisteredInKarevan;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.IsRegisteredInKarevan;

namespace Sahmie.Core.Contract.Periods.DomainServices.PeriodDomainService
{
    public interface IPeriodDomainService : IQueryRepository
    {
        Task<DomainBusinessResult<Sarfasl>> CreateSarFasl(CreateSarfaslCommand command);
        Task<DomainBusinessResult<OrganSarfasl>> CreateOrganSarFasl(CreateOrganSarfaslCommand command);
    }
}