using CompletionInfo.Core.Domain.Common.DomainBusiness;
using Maad.Utilities.Services.DependentyInjection;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.Contract.Organs.DomainServices.GetServiceGraph
{
    public interface IGetServiceGraph : IScopeLifetime
    {
        Task<DomainBusinessResult<Organ?>> GetGraph(GetOrganGraphInputModel model);
    }
}
