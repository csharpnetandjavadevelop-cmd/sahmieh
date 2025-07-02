using CompletionInfo.Core.Domain.Common.DomainBusiness;
using Maad.Utilities.Services.DependentyInjection;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph
{
    public interface IGetPeriodGraph : IScopeLifetime
    {
        Task<DomainBusinessResult<Period?>> GetGraph(GetPeriodGraphInputModel model);
    }
}
