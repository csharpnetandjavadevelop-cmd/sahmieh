using Maad.Infra.Data.Sql.Commands;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Organs.DomainServices.GetTypesOrganGraph;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Infra.Sql.Command.Common;

namespace Sahmie.Infra.Sql.Command.Organs.Repositories
{
    public class OrganCommandRepository : BaseCommandRepository<Organ, SahmieCommandDbContext>, IOrganCommandRepository
    {
        //private readonly ICacheAdapter _cacheAdapter;
        //private readonly CacheKeys _cacheKeys;
        public OrganCommandRepository(SahmieCommandDbContext dbContext/*, ICacheAdapter cacheAdapter, CacheKeys cacheKeys*/) : base(dbContext)
        {
            //_cacheAdapter = cacheAdapter;
            //_cacheKeys = cacheKeys;
        }

        public async Task<Organ?> GetGraph(GetOrganGraphInputModel model)
        {
            var query = _dbContext.Organs
                //.Where(s => !s.)
                .AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(s => s.Id == model.Id);
            if (model.BusinessId != null)
                query = query.Where(s => s.BusinessId == model.BusinessId);
            if (model.Title != null)
                query = query.Where(s => s.Title == model.Title);
            if (model.Description != null)
                query = query.Where(s => s.Description == model.Description);
             

            return await query.AsSplitQuery().FirstOrDefaultAsync();
        }

        public async Task<TypesOrgan?> GetGraph(GetTypesOrganGraphInputModel model)
        {
            var query = _dbContext.TypesOrgans
                //.Where(s => !s.)
                .AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(s => s.Id == model.Id);
            if (model.BusinessId != null)
                query = query.Where(s => s.BusinessId == model.BusinessId);
            if (model.Title != null)
                query = query.Where(s => s.Title == model.Title);
            if (model.Description != null)
                query = query.Where(s => s.Description == model.Description);


            return await query.AsSplitQuery().FirstOrDefaultAsync();
        }

    }
}
