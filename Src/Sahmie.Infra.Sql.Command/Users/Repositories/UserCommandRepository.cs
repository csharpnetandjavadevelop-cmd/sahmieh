using Maad.Infra.Data.Sql.Commands;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Infra.Sql.Command.Common;

namespace Sahmie.Infra.Sql.Command.Users.Repositories
{
    public class UserCommandRepository : BaseCommandRepository<User, SahmieCommandDbContext>, IUserCommandRepository
    {
        //private readonly ICacheAdapter _cacheAdapter;
        //private readonly CacheKeys _cacheKeys;
        public UserCommandRepository(SahmieCommandDbContext dbContext/*, ICacheAdapter cacheAdapter, CacheKeys cacheKeys*/) : base(dbContext)
        {
            //_cacheAdapter = cacheAdapter;
            //_cacheKeys = cacheKeys;
        }

        public Task<User?> GetGraph(GetUserGraphInputModel model)
        {
            throw new NotImplementedException();
        }
    }
}
