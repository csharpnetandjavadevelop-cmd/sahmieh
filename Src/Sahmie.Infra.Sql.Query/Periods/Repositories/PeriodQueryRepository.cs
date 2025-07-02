using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.RequestResponce.Organs.Queries.Organs.GetOrganByTitle;
using Microsoft.EntityFrameworkCore;
using Sahmie.Core.RequestResponce.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponce.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponce.Periods.Queries.Periods.GetPeriodByTitle;
using Sahmie.Core.RequestResponce.Periods.Queries.Periods.GetPeriods;
using Sahmie.Core.RequestResponce.Periods.Queries.Periods.GetPeriodById;

namespace Sahmie.Infra.Sql.Query.Periods.Repositories;

public class PeriodQueryRepository : BaseQueryRepository<SahmieQueryDbContext>, IPeriodQueryRepository
{
    #region DI & Ctor
    public PeriodQueryRepository(SahmieQueryDbContext dbContext) : base(dbContext)
    {
    }
    #endregion

    #region Period


    #region GetOrganByTitle

    public async Task<GetPeriodByTitleResponse> GetPeriodByTitleAsync(string title)
    {
        var Period = await _dbContext.Periods
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.Title == title)
            .Select(q => new GetPeriodByTitleResponse()
            {
                Id = q.Id,
                Title = q.Title
            })
            .FirstOrDefaultAsync();

        return Period;
    }

    #endregion

    #region GetPeriodsAsync
    public async Task<List<GetPeriodsResponse>> GetPeriodsAsync()
    {
        var list = await _dbContext.Periods
            .AsNoTracking()
            .Where(q => q.Deleted == false)
            .Select(q => new GetPeriodsResponse()
            {
                Id = q.Id,
                Title = q.Title
            })
            .ToListAsync();

        return list;
    }
    #endregion

    #region GetPeriodByIdAsync
    public async Task<GetPeriodByIdResponse> GetPeriodByIdAsync(long id)
    {
        var Period = await _dbContext.Periods
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.Id == id)
            .Select(q => new GetPeriodByIdResponse()
            {
                Id = q.Id,
                Title = q.Title
            })
            .FirstOrDefaultAsync();

        return Period;
    }

    #endregion

    #endregion

}