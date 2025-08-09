using Maad.Infra.Data.Sql.Commands;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Sahmie.Core.Contract.Exceptions.Commands;
using Sahmie.Core.Contract.Exceptions.DomainServices.GetExceptionGraph;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Organs.DomainServices.GetTypesOrganGraph;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Infra.Sql.Command.Common;

namespace Sahmie.Infra.Sql.Command.Exceptions.Repositories
{
    public class ExceptionCommandRepository : BaseCommandRepository<Core.Domain.Exceptions.Entities.Exception, SahmieCommandDbContext>, IExceptionCommandRepository
    {
        //private readonly ICacheAdapter _cacheAdapter;
        //private readonly CacheKeys _cacheKeys;
        public ExceptionCommandRepository(SahmieCommandDbContext dbContext/*, ICacheAdapter cacheAdapter, CacheKeys cacheKeys*/) : base(dbContext)
        {
            //_cacheAdapter = cacheAdapter;
            //_cacheKeys = cacheKeys;
        }

        public async Task<Core.Domain.Exceptions.Entities.Exception?> GetGraph(GetExceptionGraphInputModel model)
        {
            var query = _dbContext.Exceptions
                .Where(s => !s.IsDeleted)
                .AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(s => s.Id == model.Id);
            if (model.BusinessId != null)
                query = query.Where(s => s.BusinessId == model.BusinessId);
            if (model.NationalCode != null)
                query = query.Where(s => s.NationalCode.Value == model.NationalCode);

            return await query.AsSplitQuery().FirstOrDefaultAsync();
        }
    }
}
