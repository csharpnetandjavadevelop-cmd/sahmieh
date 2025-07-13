using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Common;
using Microsoft.EntityFrameworkCore;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriods;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsByPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslsBySarfaslId;
using Maad.Utilities.Extentions;
using Maad.Utilities.Services.Localizations;

namespace Sahmie.Infra.Sql.Query.Periods.Repositories;

public class PeriodQueryRepository : BaseQueryRepository<SahmieQueryDbContext>, IPeriodQueryRepository
{
    private readonly ITranslator translator;
    #region DI & Ctor

    public PeriodQueryRepository(SahmieQueryDbContext dbContext, ITranslator translator) : base(dbContext)
    {
        this.translator = translator;
    }
    #endregion

    #region Period 

    #region GetPeriodByIdAsync
    public async Task<GetPeriodByIdResponse> GetPeriodByIdAsync(long id)
    {
        var Period = await _dbContext.Periods
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.Id == id)
            .Select(q => new GetPeriodByIdResponse()
            {
                Id = q.Id,
                Title = q.Title,
                FromDate = q.FromDate,
                ToDate = q.ToDate,
                Type = (PeriodType)q.Type,
                //TypeString = translator.GetString(((PeriodType)q.Type).GetEnumDescription())
            })
            .FirstOrDefaultAsync();

        switch (Period.Type)
        {
            case PeriodType.Haj:
                Period.TypeString = "حج تمتع";
                break;
            case PeriodType.Umrah:
                Period.TypeString = "عمره مفرده";
                break;
            default:
                break;
        }

        return Period;
    }

    #endregion

    #region GetPeriodByTitle

    public async Task<GetPeriodByTitleResponse> GetPeriodByTitleAsync(string title)
    {
        var Period = await _dbContext.Periods
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.Title == title)
            .Select(q => new GetPeriodByTitleResponse()
            {
                Id = q.Id,
                Title = q.Title,
                FromDate = q.FromDate,
                ToDate = q.ToDate,
                Type = (PeriodType)q.Type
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
                Title = q.Title,
                FromDate = q.FromDate,
                ToDate = q.ToDate,
                Type = (PeriodType)q.Type,
                HasSubPeriod = false
            })
            .ToListAsync();

        foreach (var period in list)
        {
            switch (period.Type)
            {
                case PeriodType.Haj:
                    period.TypeString = "حج تمتع";
                    break;
                case PeriodType.Umrah:
                    period.TypeString = "عمره مفرده";
                    break;
                default:
                    break;
            }
            var sub = await _dbContext.SubPeriods
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.PeriodId == period.Id)
            .Select(q => new
            {
                subs = q.Id,
            })
            .ToListAsync();
            if (sub.Count > 0)
            {
                period.HasSubPeriod = true;
            }
        }

        return list;
    }
    #endregion 

    #endregion

    #region SubPeriod 

    #region GetSubPeriodByIdAsync
    public async Task<GetSubPeriodByIdResponse> GetSubPeriodByIdAsync(long id)
    {
        var SubPeriod = await _dbContext.SubPeriods
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.Id == id)
            .Select(q => new GetSubPeriodByIdResponse()
            {
                Id = q.Id,
                Title = q.Title,
                FromDate = q.FromDate,
                ToDate = q.ToDate,
                Description = q.Description,
                PeriodId = q.PeriodId
            })
            .FirstOrDefaultAsync();

        return SubPeriod;
    }

    #endregion

    #region GetSubPeriodByTitle

    public async Task<GetSubPeriodByTitleResponse> GetSubPeriodByTitleAsync(string title)
    {
        var SubPeriod = await _dbContext.SubPeriods
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.Title == title)
            .Select(q => new GetSubPeriodByTitleResponse()
            {
                Id = q.Id,
                Title = q.Title,
                FromDate = q.FromDate,
                ToDate = q.ToDate,
                Description = q.Description,
                PeriodId = q.PeriodId
            })
            .FirstOrDefaultAsync();

        return SubPeriod;
    }

    #endregion

    #region GetSubPeriodsByPeriodIdAsync
    public async Task<List<GetSubPeriodsByPeriodIdResponse>> GetSubPeriodsByPeriodIdAsync(long periodId)
    {
        var list = await _dbContext.SubPeriods
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.PeriodId == periodId)
            .Select(q => new GetSubPeriodsByPeriodIdResponse()
            {
                Id = q.Id,
                Title = q.Title,
                FromDate = q.FromDate,
                ToDate = q.ToDate,
                Description = q.Description,
                PeriodId = q.PeriodId
            })
            .ToListAsync();

        return list;
    }
    #endregion

    #endregion

    #region Sarfasl 

    #region GetSarfaslByIdAsync
    public async Task<GetSarfaslByIdResponse> GetSarfaslByIdAsync(long id)
    {
        var Sarfasl = await _dbContext.Sarfasls
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.Id == id)
            .Select(q => new GetSarfaslByIdResponse()
            {
                Id = q.Id,
                Title = q.Title,
                IsActive = q.IsActive,
                KargroupId = q.KargroupId,
                ManagerUserId = q.ManagerUserId,
                NotDispatchYears = q.NotDispatchYears,
                OrganId = q.OrganId,
                SahmiehCount = q.SahmiehCount,
                SubPeriodId = q.SubPeriodId,
                TypeRegistry = q.TypeRegistry
            })
            .FirstOrDefaultAsync();

        return Sarfasl;
    }

    #endregion

    #region GetSarfaslByTitle

    public async Task<GetSarfaslByTitleResponse> GetSarfaslByTitleAsync(string title)
    {
        var Sarfasl = await _dbContext.Sarfasls
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.Title == title)
            .Select(q => new GetSarfaslByTitleResponse()
            {
                Id = q.Id,
                Title = q.Title,
                IsActive = q.IsActive,
                KargroupId = q.KargroupId,
                ManagerUserId = q.ManagerUserId,
                NotDispatchYears = q.NotDispatchYears,
                OrganId = q.OrganId,
                SahmiehCount = q.SahmiehCount,
                SubPeriodId = q.SubPeriodId,
                TypeRegistry = q.TypeRegistry
            })
            .FirstOrDefaultAsync();

        return Sarfasl;
    }

    #endregion

    #region GetSarfaslsBySubPeriodIdAsync
    public async Task<List<GetSarfaslsBySubPeriodIdResponse>> GetSarfaslsBySubPeriodIdAsync(long SubPeriodId)
    {
        var list = await _dbContext.Sarfasls
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.SubPeriodId == SubPeriodId)
            .Select(q => new GetSarfaslsBySubPeriodIdResponse()
            {
                Id = q.Id,
                Title = q.Title,
                IsActive = q.IsActive,
                KargroupId = q.KargroupId,
                ManagerUserId = q.ManagerUserId,
                NotDispatchYears = q.NotDispatchYears,
                OrganId = q.OrganId,
                SahmiehCount = q.SahmiehCount,
                SubPeriodId = q.SubPeriodId,
                TypeRegistry = q.TypeRegistry
            })
            .ToListAsync();

        return list;
    }
    #endregion

    #endregion

    #region OrganSarfasl 

    #region GetOrganSarfaslByIdAsync
    public async Task<GetOrganSarfaslByIdResponse> GetOrganSarfaslByIdAsync(long id)
    {
        var OrganSarfasl = await _dbContext.OrganSarfasls
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.Id == id)
            .Select(q => new GetOrganSarfaslByIdResponse()
            {
                OrganId = q.OrganId,
                ProvinceId = q.ProvinceId,
                SahmiehCount = q.SahmiehCount,
                ManagerUserId = q.ManagerUserId,
                SarfaslId = q.ManagerUserId
            })
            .FirstOrDefaultAsync();

        return OrganSarfasl;
    }

    #endregion

    #region GetOrganSarfaslsBySarfaslIdAsync
    public async Task<List<GetOrganSarfaslsBySarfaslIdResponse>> GetOrganSarfaslsBySarfaslIdAsync(long SarfaslId)
    {
        var list = await _dbContext.OrganSarfasls
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.SarfaslId == SarfaslId)
            .Select(q => new GetOrganSarfaslsBySarfaslIdResponse()
            {
                OrganId = q.OrganId,
                ProvinceId = q.ProvinceId,
                SahmiehCount = q.SahmiehCount,
                ManagerUserId = q.ManagerUserId,
                SarfaslId = q.ManagerUserId
            })
            .ToListAsync();

        return list;
    }
    #endregion

    #endregion

}