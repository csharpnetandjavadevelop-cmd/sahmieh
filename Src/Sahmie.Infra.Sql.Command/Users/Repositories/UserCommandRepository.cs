using Maad.Infra.Data.Sql.Commands;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore;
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

        public async Task<User?> GetGraph(GetUserGraphInputModel model)
        {
            var query = _dbContext.Users
                //.Where(s => !s.)
                .AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(s => s.Id == model.Id);
            if (model.BusinessId != null)
                query = query.Where(s => s.BusinessId == model.BusinessId);

            query = query.Include(s => s.Roles.Where(c => c.IsDeleted == false));

            return await query.AsSplitQuery().FirstOrDefaultAsync();
        }
    }
}
