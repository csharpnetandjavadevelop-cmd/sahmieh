using Maad.Utilities.Services.DependentyInjection;
using Sahmie.Core.Contract.Exceptions.DomainServices.GetExceptionGraph;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Core.Contract.Exceptions.DomainServices.GetExceptionGraph
{
    public interface IGetExceptionGraph : IScopeLifetime
    {
        Task<DomainBusinessResult<Domain.Exceptions.Entities.Exception?>> GetGraph(GetExceptionGraphInputModel model);
    }
}
