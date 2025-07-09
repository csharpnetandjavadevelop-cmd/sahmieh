using Maad.Utilities.Services.DependentyInjection;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph
{
    public interface IGetOrganGraph : IScopeLifetime
    {
        Task<DomainBusinessResult<Organ?>> GetGraph(GetOrganGraphInputModel model);
    }
}
