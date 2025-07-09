using Maad.Utilities.Services.DependentyInjection;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.SahmiehCerts.Entities;

namespace Sahmie.Core.Contract.SahmiehCerts.DomainServices.GetSahmieGraph
{
    public interface IGetSahmieGraph : IScopeLifetime
    {
        Task<DomainBusinessResult<SahmieCertificate?>> GetGraph(GetSahmieGraphInputModel model);
    }
}
