using Maad.Core.Domain.Data;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Domain.Users.Entities;

namespace Sahmie.Core.Contract.Users.Commands
{
    public interface IUserCommandRepository : ICommandRepository<User>
    {
        Task<User?> GetGraph(GetUserGraphInputModel model);
    }
}
