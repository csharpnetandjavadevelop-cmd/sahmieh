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
using Maad.Utilities.Extentions;
using Maad.Utilities.Services.Localizations;
using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfasls;
using Maad.Utilities.DateTimes;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodsDropDown;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsDropDown;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.RequestResponse.Users.Queries.Users.GetUsers;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsByOrganIdDropDown;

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
                Year = q.Year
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
                Type = (PeriodType)q.Type,
                Year = q.Year
            })
            .FirstOrDefaultAsync();

        return Period;
    }

    #endregion

    #region GetPeriodsAsync
    public async Task<DataResult<List<GetPeriodsResponse>>> GetPeriodsAsync(GetPeriodsQuery query)
    {
        var periods = await _dbContext.Periods
            .AsNoTracking()
            .Where(q => q.Deleted == false
            && (query.Title == null || q.Title.Contains(query.Title))
            && (query.Type == null || q.Type == (PeriodType)query.Type)
            )
            .Select(q => new GetPeriodsResponse()
            {
                Id = q.Id,
                Title = q.Title,
                FromDate = q.FromDate.ToShortPersianDateString(),
                ToDate = q.ToDate.ToShortPersianDateString(),
                Type = (PeriodType)q.Type,
                TypeString = q.TypeString,
                Year = q.Year,
                //HasSubPeriod = false
                SubPeriods = null
            })
            .ToListAsync();

        //foreach (var period in periods)
        //{
        //    var sub = await _dbContext.SubPeriods
        //    .AsNoTracking()
        //    .Where(q => q.Deleted == false && q.PeriodId == period.Id)
        //    .Select(q => new
        //    {
        //        subs = q.Id,
        //    })
        //    .ToListAsync();
        //    if (sub.Count > 0)
        //    {
        //        period.HasSubPeriod = true;
        //    }
        //}
        foreach (var period in periods)
        {
            //switch (period.Type)
            //{
            //    case PeriodType.Haj:
            //        period.TypeString = "حج تمتع";
            //        break;
            //    case PeriodType.Umrah:
            //        period.TypeString = "عمره مفرده";
            //        break;
            //    default:
            //        break;
            //}
            var list = from sp in _dbContext.SubPeriods
                       join p in _dbContext.Periods on sp.PeriodId equals p.Id
                       where sp.Deleted == false && sp.PeriodId == period.Id
                       select new SubPeriodsResponse()
                       {
                           Id = sp.Id,
                           Title = sp.Title,
                           FromDate = sp.FromDate.ToShortPersianDateString(),
                           ToDate = sp.ToDate.ToShortPersianDateString(),
                           Description = sp.Description,
                           PeriodId = sp.PeriodId,
                           PeriodTitle = p.Title
                       };
            period.SubPeriods = list.ToList();
        }

        var cnt = periods.Count();

        var res = new DataResult<List<GetPeriodsResponse>>()
        {
            Data = periods.Skip(query.PageSize * (query.PageNumber - 1)).Take(query.PageSize).ToList(),
            TotalCount = cnt
        };
        return res;
    }
    #endregion

    #region GetPeriodsDropDownAsync
    public async Task<List<GetPeriodsDropDownResponse>> GetPeriodsDropDownAsync(GetPeriodsDropDownQuery query)
    {
        var periods = await _dbContext.Periods
            .AsNoTracking()
            .Where(q => q.Deleted == false)
            .Select(q => new GetPeriodsDropDownResponse()
            {
                Value = q.Id,
                Label = q.Title
            })
            .ToListAsync();

        return periods;
    }
    #endregion

    #endregion

    #region SubPeriod 

    #region GetSubPeriodByIdAsync
    public async Task<GetSubPeriodByIdResponse> GetSubPeriodByIdAsync(long id)
    {
        var SubPeriod = from sp in _dbContext.SubPeriods
                        join p in _dbContext.Provinces on sp.PeriodId equals p.Id
                        where sp.Deleted == false && sp.Id == id
                        select new GetSubPeriodByIdResponse()
                        {
                            Id = sp.Id,
                            Title = sp.Title,
                            FromDate = sp.FromDate,
                            ToDate = sp.ToDate,
                            Description = sp.Description,
                            PeriodId = sp.PeriodId,
                            PeriodTitle = p.Title
                        };

        return SubPeriod.FirstOrDefault();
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

    #region GetSubPeriodsDropDownAsync
    public async Task<List<GetSubPeriodsDropDownResponse>> GetSubPeriodsDropDownAsync(GetSubPeriodsDropDownQuery query)
    {
        var list = await _dbContext.SubPeriods
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.PeriodId == query.PeriodId)
            .Select(q => new GetSubPeriodsDropDownResponse()
            {
                Value = q.Id,
                Label = q.Title,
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
        var Sarfasl = from s in _dbContext.Sarfasls
                      join o in _dbContext.Organs on s.OrganId equals o.Id
                      join user in _dbContext.Users on s.ManagerUserId equals user.Id
                      where s.Deleted == false && s.Id == id
                      select new GetSarfaslByIdResponse()
                      {
                          Id = s.Id,
                          Title = s.Title,
                          IsActive = s.IsActive,
                          //KargroupId = s.KargroupId,
                          ManagerUser = new Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslById.user()
                          { Id = s.ManagerUserId, FirstName = user.FirstName, LastName = user.LastName, MobileNo = user.MobileNo, NationalCode = user.NationalCode },
                          NotDispatchYears = s.NotDispatchYears,
                          OrganId = s.OrganId,
                          SahmiehCount = s.SahmiehCount,
                          SubPeriodId = s.SubPeriodId,
                          TypeRegistry = s.TypeRegistry,
                          OrganTitle = o.Title,
                          IsFollowParent = s.IsFollowParent
                      };

        return Sarfasl.FirstOrDefault();
    }

    #endregion

    #region GetSarfaslByTitle

    public async Task<GetSarfaslByTitleResponse> GetSarfaslByTitleAsync(string title)
    {
        var Sarfasl = from s in _dbContext.Sarfasls
                      join user in _dbContext.Users on s.ManagerUserId equals user.Id
                      where s.Deleted == false && s.Title == title
                      select new GetSarfaslByTitleResponse()
                      {
                          Id = s.Id,
                          Title = s.Title,
                          IsActive = s.IsActive,
                          //KargroupId = s.KargroupId,
                          ManagerUser = new Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslByTitle.user()
                          { Id = s.ManagerUserId, FirstName = user.FirstName, LastName = user.LastName, MobileNo = user.MobileNo, NationalCode = user.NationalCode },
                          NotDispatchYears = s.NotDispatchYears,
                          OrganId = s.OrganId,
                          SahmiehCount = s.SahmiehCount,
                          SubPeriodId = s.SubPeriodId,
                          TypeRegistry = s.TypeRegistry
                      };

        return Sarfasl.FirstOrDefault();
    }

    #endregion

    #region GetSarfaslsBySubPeriodIdAsync
    public async Task<List<GetSarfaslsBySubPeriodIdResponse>> GetSarfaslsBySubPeriodIdAsync(long SubPeriodId)
    {
        var list = from s in _dbContext.Sarfasls
                   join user in _dbContext.Users on s.ManagerUserId equals user.Id
                   where s.Deleted == false && s.SubPeriodId == SubPeriodId
                   select new GetSarfaslsBySubPeriodIdResponse()
                   {
                       Id = s.Id,
                       Title = s.Title,
                       IsActive = s.IsActive,
                       //KargroupId = s.KargroupId,
                       ManagerUser = new Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId.user()
                       { Id = s.ManagerUserId, FirstName = user.FirstName, LastName = user.LastName, MobileNo = user.MobileNo, NationalCode = user.NationalCode },
                       NotDispatchYears = s.NotDispatchYears,
                       OrganId = s.OrganId,
                       SahmiehCount = s.SahmiehCount,
                       SubPeriodId = s.SubPeriodId,
                       TypeRegistry = s.TypeRegistry
                   };
        return list.ToList();
    }
    #endregion

    #region GetSarfaslsByOrganIdDropDownAsync
    public async Task<List<GetSarfaslsByOrganIdDropDownResponse>> GetSarfaslsByOrganIdDropDownAsync(long SubPeriodId)
    {
        var list = from s in _dbContext.Sarfasls
                   join user in _dbContext.Users on s.ManagerUserId equals user.Id
                   where s.Deleted == false && s.SubPeriodId == SubPeriodId
                   select new GetSarfaslsByOrganIdDropDownResponse()
                   {
                       Value = s.Id,
                       Label = s.Title,
                   };
        return list.ToList();
    }
    #endregion

    #region GetSarfaslsAsync
    public async Task<DataResult<List<GetSarfaslsResponse>>> GetSarfaslsAsync(GetSarfaslsQuery query)
    {
        var sarfasls = from s in _dbContext.Sarfasls
                       join sp in _dbContext.SubPeriods on s.SubPeriodId equals sp.Id
                       join o in _dbContext.Organs on s.OrganId equals o.Id
                       join user in _dbContext.Users on s.ManagerUserId equals user.Id
                       where s.Deleted == false
                        && (query.Title == null || s.Title.Contains(query.Title))
                         && (query.SubPeriodId == null || s.SubPeriodId == query.SubPeriodId)
                          && (query.OrganId == null || s.OrganId == query.OrganId)
                          && (query.TypeRegister == null || s.TypeRegistry == query.TypeRegister)

                       select new GetSarfaslsResponse()
                       {
                           Id = s.Id,
                           Title = s.Title,
                           IsActive = s.IsActive,
                           //KargroupId = s.KargroupId,
                           ManagerUser = new Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfasls.user()
                           { Id = s.ManagerUserId, FirstName = user.FirstName, LastName = user.LastName, MobileNo = user.MobileNo, NationalCode = user.NationalCode },
                           NotDispatchYears = s.NotDispatchYears,
                           OrganId = s.OrganId,
                           SahmiehCount = s.SahmiehCount,
                           SubPeriodId = s.SubPeriodId,
                           TypeRegistry = s.TypeRegistry,
                           OrganTitle = o.Title,
                           SubPeriodTitle = sp.Title,
                           IsFollowParent = s.IsFollowParent,
                       };

        foreach (var sarfasl in sarfasls)
        {
            var list = from os in _dbContext.OrganSarfasls
                       join o in _dbContext.Organs on os.OrganId equals o.Id
                       where os.Deleted == false && os.SarfaslId == sarfasl.Id
                       select new OrganSarfaslsResponse()
                       {
                           OrganId = os.OrganId,
                           ProvinceId = os.ProvinceId,
                           SahmiehCount = os.SahmiehCount,
                           ManagerUserId = os.ManagerUserId,
                           SarfaslId = os.ManagerUserId,
                           OrganTitle = o.Title
                       };
            sarfasl.OrganSarfasls = list.ToList();
        }


        var res = new DataResult<List<GetSarfaslsResponse>>()
        {
            TotalCount = sarfasls.Count(),
            Data = sarfasls.Skip(query.PageSize * (query.PageNumber - 1)).Take(query.PageSize).ToList(),
        };

        return res;
    }
    #endregion

    #endregion

    #region OrganSarfasl 

    #region GetOrganSarfaslByIdAsync
    public async Task<GetOrganSarfaslByIdResponse> GetOrganSarfaslByIdAsync(long id)
    {
        var OrganSarfasl = from os in _dbContext.OrganSarfasls
                           join p in _dbContext.Provinces on os.ProvinceId equals p.Id
                           join o in _dbContext.Organs on os.OrganId equals o.Id
                           join user in _dbContext.Users on os.ManagerUserId equals user.Id
                           where os.Deleted == false && os.Id == id
                           select new GetOrganSarfaslByIdResponse()
                           {
                               OrganId = os.OrganId,
                               ProvinceId = os.ProvinceId,
                               SahmiehCount = os.SahmiehCount,
                               ManagerUser = new getOrganSarfaslUser()
                               { Id = os.ManagerUserId, FirstName = user.FirstName, LastName = user.LastName, MobileNo = user.MobileNo, NationalCode = user.NationalCode },
                               SarfaslId = os.ManagerUserId,
                               ProvinceTitle = p.Title,
                               OrganTitle = o.Title
                           };

        return OrganSarfasl.FirstOrDefault();
    }

    #endregion

    #region GetOrganSarfaslsAsync
    public async Task<DataResult<List<GetOrganSarfaslsResponse>>> GetOrganSarfaslsAsync(GetOrganSarfaslsQuery query)
    {
        var organSarfasls = await _dbContext.OrganSarfasls
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.OrganId == query.OrganId
                    && (query.SarfaslId == null || q.SarfaslId == query.SarfaslId)
                    && (query.ProvinceId == null || q.ProvinceId == query.ProvinceId))
            .Select(q => new GetOrganSarfaslsResponse()
            {
                OrganId = q.OrganId,
                ProvinceId = q.ProvinceId,
                SahmiehCount = q.SahmiehCount,
                ManagerUserId = q.ManagerUserId,
                SarfaslId = q.ManagerUserId
            })
            .ToListAsync();

        var cnt = organSarfasls.Count();

        var res = new DataResult<List<GetOrganSarfaslsResponse>>()
        {
            Data = organSarfasls.Skip(query.PageSize * (query.PageNumber - 1)).Take(query.PageSize).ToList(),
            TotalCount = cnt
        };
        return res;
    }
    #endregion

    #endregion

}