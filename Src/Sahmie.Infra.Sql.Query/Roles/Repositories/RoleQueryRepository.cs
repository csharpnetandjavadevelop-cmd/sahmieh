using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Core.Contract.Roles.Queries;

namespace Sahmie.Infra.Sql.Query.Roles.Repositories;

public class RoleQueryRepository : BaseQueryRepository<SahmieQueryDbContext>, IRoleQueryRepository
{
    #region DI & Ctor
    public RoleQueryRepository(SahmieQueryDbContext dbContext) : base(dbContext)
    {
    }
    #endregion
     

}