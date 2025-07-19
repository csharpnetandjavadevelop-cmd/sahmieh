using Maad.Utilities.Services.DependentyInjection;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.Contract.Organs.DomainServices.GetTypesOrganGraph
{
    public interface IGetTypesOrganGraph : IScopeLifetime
    {
        Task<DomainBusinessResult<TypesOrgan?>> GetGraph(GetTypesOrganGraphInputModel model);
    }
}
