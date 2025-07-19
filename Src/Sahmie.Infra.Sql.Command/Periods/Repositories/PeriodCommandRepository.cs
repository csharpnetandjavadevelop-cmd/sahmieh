using Maad.Infra.Data.Sql.Commands;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Infra.Sql.Command.Common;

namespace Sahmie.Infra.Sql.Command.Periods.Repositories
{
    public class PeriodCommandRepository : BaseCommandRepository<Period, SahmieCommandDbContext>, IPeriodCommandRepository
    {
        //private readonly ICacheAdapter _cacheAdapter;
        //private readonly CacheKeys _cacheKeys;
        public PeriodCommandRepository(SahmieCommandDbContext dbContext/*, ICacheAdapter cacheAdapter, CacheKeys cacheKeys*/) : base(dbContext)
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

            if (model.IncludeSubPeriodsModel != null)
            {
                var subPeriodModel = model.IncludeSubPeriodsModel;
                var hasSubPeriodFilters = subPeriodModel.NeedAll.HasValue
                    || subPeriodModel.Id.HasValue
                    || !string.IsNullOrWhiteSpace(subPeriodModel.Title)
                    || !string.IsNullOrWhiteSpace(subPeriodModel.Description)
                    || subPeriodModel.FromDate != null
                    || subPeriodModel.ToDate != null;

                if (hasSubPeriodFilters)
                {

                    var needAllSubPeriods = subPeriodModel.NeedAll ?? false;
                    query = query.Include(s => s.SubPeriods.Where(c =>
                        //!c.IsDeleted &&
                        (needAllSubPeriods ||
                         (subPeriodModel.Id.HasValue && c.Id == subPeriodModel.Id) ||
                         (!string.IsNullOrWhiteSpace(subPeriodModel.Title) && c.Title == subPeriodModel.Title)
                         || (!string.IsNullOrWhiteSpace(subPeriodModel.Description) && c.Description == subPeriodModel.Description)
                         || (c.FromDate == subPeriodModel.FromDate)
                         || (c.ToDate == subPeriodModel.ToDate))));


                    if (subPeriodModel.IncludeSarfaslModel != null)
                    {
                        var sarfaslModel = subPeriodModel.IncludeSarfaslModel;
                        var hasSarfaslFilters = sarfaslModel.NeedAll.HasValue
                            || sarfaslModel.Id.HasValue
                            || !string.IsNullOrWhiteSpace(sarfaslModel.Title)
                            || sarfaslModel.OrganId > 0
                            || sarfaslModel.KargroupId > 0
                            || sarfaslModel.ManagerUserId > 0
                            || sarfaslModel.NotDispatchYears > 0
                            || sarfaslModel.SahmiehCount > 0;

                        if (hasSarfaslFilters)
                        {
                            var needAllActions = sarfaslModel.NeedAll ?? false;
                            query = ((IIncludableQueryable<Period, IEnumerable<SubPeriod>>)query)
                                .ThenInclude(c => c.Sarfasls.Where(a =>
                                    //!a.IsDeleted &&
                                    (needAllActions ||
                                     (sarfaslModel.Id.HasValue && a.Id == sarfaslModel.Id) ||
                                     (!string.IsNullOrWhiteSpace(sarfaslModel.Title) && a.Title == sarfaslModel.Title)
                                     || a.OrganId == sarfaslModel.OrganId
                                     //|| a.KargroupId == sarfaslModel.KargroupId
                                     || a.ManagerUserId == sarfaslModel.ManagerUserId
                                     || a.NotDispatchYears == sarfaslModel.NotDispatchYears
                                     || a.SahmiehCount == sarfaslModel.SahmiehCount

                                     )));
                        }

                        if (sarfaslModel.IncludeOrganSarfaslModel != null)
                        {
                            var organSarfaslModel = sarfaslModel.IncludeOrganSarfaslModel;
                            var hasOrganSarfaslFilters = organSarfaslModel.NeedAll.HasValue
                                || organSarfaslModel.Id.HasValue
                                || organSarfaslModel.OrganId > 0
                                || organSarfaslModel.ProvinceId > 0
                                || organSarfaslModel.ManagerUserId > 0
                                || organSarfaslModel.SarfaslId > 0
                                || organSarfaslModel.SahmiehCount > 0;

                            //if (hasOrganSarfaslFilters)
                            //{
                            //    var needAllOrganSarfasl = organSarfaslModel.NeedAll ?? false;
                            //    query = ((IIncludableQueryable<Period, IEnumerable<SubPeriod>>)query)
                            //        .ThenInclude(c => c.Sarfasls.Where(a =>
                            //            //!a.IsDeleted &&
                            //            (needAllOrganSarfasl ||
                            //             (organSarfaslModel.Id.HasValue && a.Id == organSarfaslModel.Id) ||
                            //             (!string.IsNullOrWhiteSpace(organSarfaslModel.Title) && a.Title == organSarfaslModel.Title)
                            //             || a.OrganId == organSarfaslModel.OrganId
                            //             || a.KargroupId == organSarfaslModel.KargroupId
                            //             || a.ManagerUserId == organSarfaslModel.ManagerUserId
                            //             || a.NotDispatchYears == organSarfaslModel.NotDispatchYears
                            //             || a.SahmiehCount == organSarfaslModel.SahmiehCount

                            //             )));
                            //}
                        }
                    }

                }
            }

            return await query.AsSplitQuery().FirstOrDefaultAsync();
        }

    }
}
