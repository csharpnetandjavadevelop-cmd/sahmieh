using Maad.Utilities.Services.DependentyInjection;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Users.Entities;

namespace Sahmie.Core.Contract.Users.DomainServices.GetUserGraph
{
    public interface IGetUserGraph : IScopeLifetime
    {
        Task<DomainBusinessResult<User?>> GetGraph(GetUserGraphInputModel model);
    }
}
