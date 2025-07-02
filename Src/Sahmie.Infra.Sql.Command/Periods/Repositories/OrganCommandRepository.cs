using Maad.Infra.Data.Sql.Commands;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetServiceGraph;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Infra.Sql.Command.Common;

namespace Sahmie.Infra.Sql.Command.Periods.Repositories
{
    public class OrganCommandRepository : BaseCommandRepository<Period, SahmieCommandDbContext>, IPeriodCommandRepository
    {
        //private readonly ICacheAdapter _cacheAdapter;
        //private readonly CacheKeys _cacheKeys;
        public OrganCommandRepository(SahmieCommandDbContext dbContext/*, ICacheAdapter cacheAdapter, CacheKeys cacheKeys*/) : base(dbContext)
        {
            //_cacheAdapter = cacheAdapter;
            //_cacheKeys = cacheKeys;
        }

        public async Task<Period?> GetGraph(GetPeriodGraphInputModel model)
        {
            var query = _dbContext.Periods
                //.Where(s => !s.)
                .AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(s => s.Id == model.Id);
            if (model.BusinessId != null)
                query = query.Where(s => s.BusinessId == model.BusinessId);
            if (model.Title != null)
                query = query.Where(s => s.Title == model.Title); 
             

            return await query.AsSplitQuery().FirstOrDefaultAsync();
        }
         
    }
}
