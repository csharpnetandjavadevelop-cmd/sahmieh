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
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsForExcel;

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
            .Where(q => !q.IsDeleted && q.Id == id)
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

        if (Period != null)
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
            .Where(q => !q.IsDeleted && q.Title == title)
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
            .Where(q => !q.IsDeleted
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
                       where !sp.IsDeleted && !p.IsDeleted && sp.PeriodId == period.Id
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
            .Where(q => q.IsDeleted == false)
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
                        join p in _dbContext.Periods on sp.PeriodId equals p.Id
                        where !sp.IsDeleted && !p.IsDeleted && sp.Id == id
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
            .Where(q => !q.IsDeleted && q.Title == title)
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
            .Where(q => !q.IsDeleted && q.PeriodId == periodId)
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
            .Where(q => !q.IsDeleted && q.PeriodId == query.PeriodId)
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
                      join t in _dbContext.TypesOrgans on o.TypeOrgan.Id equals t.Id
                      join sp in _dbContext.SubPeriods on s.SubPeriodId equals sp.Id
                      join p in _dbContext.Periods on sp.PeriodId equals p.Id
                      join user in _dbContext.Users on s.ManagerUserId equals user.Id
                      where !s.IsDeleted && !o.IsDeleted && !sp.IsDeleted && !p.IsDeleted && s.Id == id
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
                          PeriodId = sp.PeriodId,
                          PeriodTypeId = (int)p.Type,
                          PeriodTypeTitle = p.Type.GetEnumDescription(),
                          PeriodTitle = p.Title,
                          PeriodYear = p.Year,
                          SahmiehCount = s.SahmiehCount,
                          SubPeriodId = s.SubPeriodId,
                          TypeRegistry = s.TypeRegistry,
                          TypeOrganTitle = t.Title,
                          TypeRegistryTitle = s.TypeRegistryString,
                          OrganTitle = o.Title,
                          IsFollowParent = s.IsFollowParent,
                          IsKarevanMandetory = s.IsKarevanMandetory
                      };

        return Sarfasl.FirstOrDefault();
    }

    #endregion

    #region GetSarfaslByTitle

    public async Task<GetSarfaslByTitleResponse> GetSarfaslByTitleAsync(string title)
    {
        var Sarfasl = from s in _dbContext.Sarfasls
                      join user in _dbContext.Users on s.ManagerUserId equals user.Id
                      where !s.IsDeleted && s.Title == title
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
                          TypeRegistry = (TypeRegister)s.TypeRegistry,
                          TypeRegistryTitle = s.TypeRegistryString
                      };

        return Sarfasl.FirstOrDefault();
    }

    #endregion

    #region GetSarfaslsBySubPeriodIdAsync
    public async Task<List<GetSarfaslsBySubPeriodIdResponse>> GetSarfaslsBySubPeriodIdAsync(long SubPeriodId)
    {
        var list = from s in _dbContext.Sarfasls
                   join user in _dbContext.Users on s.ManagerUserId equals user.Id
                   where !s.IsDeleted && s.SubPeriodId == SubPeriodId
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
                       TypeRegistry = (TypeRegister)s.TypeRegistry,
                       TypeRegistryTitle = s.TypeRegistryString,
                       IsKarevanMandetory = s.IsKarevanMandetory,
                   };
        return list.ToList();
    }
    #endregion

    #region GetSarfaslsByOrganIdDropDownAsync
    public async Task<List<GetSarfaslsByOrganIdDropDownResponse>> GetSarfaslsByOrganIdDropDownAsync(GetSarfaslsByOrganIdDropDownQuery query)
    {
        if (query.Role.ToLower() == "admin")
        {
            var list = from s in _dbContext.Sarfasls
                       join o in _dbContext.Organs on s.OrganId equals o.Id
                       //join user in _dbContext.Users on s.ManagerUserId equals user.Id
                       where !s.IsDeleted && !o.IsDeleted
                       //&& (query.OrganId == 0 || s.OrganId == query.OrganId)
                       //&& (query.ProvinceId == 0 || o.ProvinceId == query.ProvinceId)
                       //&& (query.UserId == 0 || s.ManagerUserId == query.UserId)
                       select new GetSarfaslsByOrganIdDropDownResponse()
                       {
                           Value = s.Id,
                           Label = query.OrganId == 0 ? string.Concat(s.Title, " - ", o.Title) : s.Title,
                       };
            return list.ToList();
        }

        if (query.Role.ToLower() == "organ")
        {
            var list = from s in _dbContext.Sarfasls
                       join o in _dbContext.Organs on s.OrganId equals o.Id
                       //join user in _dbContext.Users on s.ManagerUserId equals user.Id
                       where !s.IsDeleted && !o.IsDeleted
                            && (s.OrganId == query.OrganId)
                            && (query.ProvinceId == 0 || o.ProvinceId == query.ProvinceId)
                            && (s.ManagerUserId == query.UserId)
                       select new GetSarfaslsByOrganIdDropDownResponse()
                       {
                           Value = s.Id,
                           Label = query.OrganId == 0 ? string.Concat(s.Title, " - ", o.Title) : s.Title,
                       };
            return list.ToList();
        }

        if (query.Role.ToLower() == "operator")
        {
            var sahmies = (from sa in _dbContext.Sahmies
                           join os in _dbContext.OrganSarfasls on sa.OrganSarfaslId equals os.Id
                           where !sa.IsDeleted && !os.IsDeleted
                               && (os.OrganId == query.OrganId)
                               && (os.ProvinceId == query.ProvinceId)
                               && (os.ManagerUserId == query.UserId)
                           select new
                           {
                               SarfaslId = sa.SarfaslId
                           }).ToList();

            var sahmieCounts = sahmies.GroupBy(x => x.SarfaslId).ToDictionary(g => g.Key, g => g.Count());

            var list = (from s in _dbContext.Sarfasls
                        join o in _dbContext.Organs on s.OrganId equals o.Id
                        join os in _dbContext.OrganSarfasls on new { s.OrganId, SarfaslId = s.Id } equals new { os.OrganId, os.SarfaslId }
                        //join user in _dbContext.Users on s.ManagerUserId equals user.Id 
                        where !s.IsDeleted && !o.IsDeleted && !os.IsDeleted
                            && (os.OrganId == query.OrganId)
                            && (os.ProvinceId == query.ProvinceId)
                            && (os.ManagerUserId == query.UserId)
                        select new
                        {
                            SarfaslId = s.Id,
                            SarfaslTitle = s.Title,
                            OrganTitle = o.Title,
                            SahmiehCount = os.SahmiehCount.ToString()// /*query.OrganId == 0 ? string.Concat(s.Title, " - ", o.Title) :*/ string.Concat(s.Title, " - تعداد سهمیه : ", os.SahmiehCount, " - باقیمانده : ", os.SahmiehCount - (sahmieCounts.TryGetValue(s.Id,out var cnt) ? cnt : 0))
                        }).ToList();

            var result = list.Select(r => new GetSarfaslsByOrganIdDropDownResponse
            {
                Value = r.SarfaslId,
                Label = string.Concat(r.SarfaslTitle, " - تعداد سهمیه : ", r.SahmiehCount, " - باقیمانده : ", int.Parse(r.SahmiehCount) - (sahmieCounts.TryGetValue(r.SarfaslId, out var cnt) ? cnt : 0))
            });


            return result.ToList();
        }

        return null;
    }
    #endregion

    #region GetSarfaslsAsync
    public async Task<DataResult<List<GetSarfaslsResponse>>> GetSarfaslsAsync(GetSarfaslsQuery query)
    {
        #region Old
        //var sarfasls = (from s in _dbContext.Sarfasls
        //                join sp in _dbContext.SubPeriods on s.SubPeriodId equals sp.Id
        //                join p in _dbContext.Periods on sp.PeriodId equals p.Id
        //                join o in _dbContext.Organs on s.OrganId equals o.Id
        //                join user in _dbContext.Users on s.ManagerUserId equals user.Id
        //                where !s.IsDeleted && !sp.IsDeleted && !p.IsDeleted && !o.IsDeleted
        //                 && (query.Title == null || s.Title.Contains(query.Title))
        //                  && (query.SubPeriodId == null || s.SubPeriodId == query.SubPeriodId)
        //                   && (query.OrganId == null || s.OrganId == query.OrganId)
        //                   && (query.TypeRegister == null || s.TypeRegistry == (TypeRegister)query.TypeRegister)
        //                   && (query.PeriodId == null || sp.PeriodId == query.PeriodId)

        //                select new GetSarfaslsResponse()
        //                {
        //                    Id = s.Id,
        //                    Title = s.Title,
        //                    IsActive = s.IsActive,
        //                    //KargroupId = s.KargroupId,
        //                    ManagerUser = new Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfasls.user()
        //                    { Id = s.ManagerUserId, FirstName = user.FirstName, LastName = user.LastName, MobileNo = user.MobileNo, NationalCode = user.NationalCode },
        //                    NotDispatchYears = s.NotDispatchYears,
        //                    OrganId = s.OrganId,
        //                    SahmiehCount = s.SahmiehCount,
        //                    SubPeriodId = s.SubPeriodId,
        //                    TypeRegistry = s.TypeRegistry,
        //                    TypeRegistryTitle = s.TypeRegistryString,
        //                    OrganTitle = o.Title,
        //                    SubPeriodTitle = sp.Title,
        //                    IsFollowParent = s.IsFollowParent,
        //                    PeriodId = p.Id,
        //                    PeriodTitle = p.Title
        //                }).ToList();

        //foreach (var sarfasl in sarfasls)
        //{
        //    var list = (from os in _dbContext.OrganSarfasls
        //                join o in _dbContext.Organs on os.OrganId equals o.Id
        //                where !os.IsDeleted && !o.IsDeleted && os.SarfaslId == sarfasl.Id
        //                select new OrganSarfaslsResponse()
        //                {
        //                    OrganId = os.OrganId,
        //                    ProvinceId = os.ProvinceId,
        //                    SahmiehCount = os.SahmiehCount,
        //                    ManagerUserId = os.ManagerUserId,
        //                    SarfaslId = os.SarfaslId,
        //                    OrganTitle = o.Title
        //                }).ToList();
        //    sarfasl.OrganSarfasls = list.ToList();

        //    sarfasl.SumSahmiehCountDedicated = list.Sum(s => s.SahmiehCount);

        //    var listSahmies = (from s in _dbContext.Sahmies
        //                       join sar in _dbContext.Sarfasls on s.SarfaslId equals sar.Id
        //                       where !sar.IsDeleted && sar.Id == sarfasl.Id
        //                       select new
        //                       {
        //                           sahmieId = s.Id,
        //                           isRegisretedInkarevan = s.IsRegisteredInKarevan
        //                       }).ToList();
        //    sarfasl.SumSahmiehRegistered = listSahmies.Count();
        //    sarfasl.SumRegisteredInKarevan = listSahmies.Where(s => s.isRegisretedInkarevan).Count();

        //}


        //var res = new DataResult<List<GetSarfaslsResponse>>()
        //{
        //    TotalCount = sarfasls.Count(),
        //    Data = sarfasls.ToList().Skip(query.PageSize * (query.PageNumber - 1)).Take(query.PageSize).ToList(),
        //};

        //return res;
        #endregion

        #region ReFactored
        var baseSarfasls = (from s in _dbContext.Sarfasls
                            join subperiods in _dbContext.SubPeriods on s.SubPeriodId equals subperiods.Id into subp
                            from sp in subp.DefaultIfEmpty()
                            join periods in _dbContext.Periods on sp.PeriodId equals periods.Id into period
                            from p in period.DefaultIfEmpty()
                            join organs in _dbContext.Organs on s.OrganId equals organs.Id into organ
                            from o in organ.DefaultIfEmpty()
                            join users in _dbContext.Users on s.ManagerUserId equals users.Id into user
                            from u in user.DefaultIfEmpty()
                            where !s.IsDeleted && !sp.IsDeleted && !p.IsDeleted && !o.IsDeleted
                                  && (query.Title == null || s.Title.Contains(query.Title))
                                  && (query.SubPeriodId == null || s.SubPeriodId == query.SubPeriodId)
                                  && (query.OrganId == null || s.OrganId == query.OrganId)
                                  && (query.TypeRegister == null || s.TypeRegistry == (TypeRegister)query.TypeRegister)
                                  && (query.PeriodId == null || sp.PeriodId == query.PeriodId)
                            select new GetSarfaslsResponse
                            {
                                Id = s.Id,
                                Title = s.Title,
                                IsActive = s.IsActive,
                                ManagerUser = new Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfasls.user
                                {
                                    Id = s.ManagerUserId,
                                    FirstName = u.FirstName,
                                    LastName = u.LastName,
                                    MobileNo = u.MobileNo,
                                    NationalCode = u.NationalCode
                                },
                                NotDispatchYears = s.NotDispatchYears,
                                OrganId = s.OrganId,
                                SahmiehCount = s.SahmiehCount,
                                SubPeriodId = s.SubPeriodId,
                                TypeRegistry = s.TypeRegistry,
                                TypeRegistryTitle = s.TypeRegistryString,
                                OrganTitle = o.Title,
                                SubPeriodTitle = sp.Title,
                                IsFollowParent = s.IsFollowParent,
                                PeriodId = p.Id,
                                PeriodTitle = p.Title,
                                IsKarevanMandetory = s.IsKarevanMandetory
                            }).ToList();

        var sarfaslIds = baseSarfasls.Select(s => s.Id).ToList();

        // --------------------
        // OrganSarfasls Batch
        // --------------------
        var organSarfaslsMap = _dbContext.OrganSarfasls
            .Where(os => !os.IsDeleted && sarfaslIds.Contains(os.SarfaslId))
            .Join(_dbContext.Organs.Where(o => !o.IsDeleted),
                os => os.OrganId,
                o => o.Id,
                (os, o) => new
                {
                    os.SarfaslId,
                    Item = new OrganSarfaslsResponse
                    {
                        OrganId = os.OrganId,
                        ProvinceId = os.ProvinceId,
                        SahmiehCount = os.SahmiehCount,
                        ManagerUserId = os.ManagerUserId,
                        SarfaslId = os.SarfaslId,
                        OrganTitle = o.Title
                    }
                })
            .GroupBy(x => x.SarfaslId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Item).ToList());

        // --------------------
        // Sahmies Batch
        // --------------------
        var sahmieGroups = _dbContext.Sahmies
            .Where(s => sarfaslIds.Contains(s.SarfaslId))
            .GroupBy(s => s.SarfaslId)
            .Select(g => new
            {
                SarfaslId = g.Key,
                Total = g.Count(),
                RegisteredInKarevan = g.Where(s => s.KarevanDetail != "").Count()
            })
            .ToList()
            .ToDictionary(g => g.SarfaslId);

        // --------------------
        // Final Aggregation
        // --------------------
        foreach (var sarfasl in baseSarfasls)
        {
            // OrganSarfasls
            if (organSarfaslsMap.TryGetValue(sarfasl.Id, out var organList))
            {
                sarfasl.OrganSarfasls = organList;
                sarfasl.SumSahmiehCountDedicated = organList.Sum(x => x.SahmiehCount);
            }
            else
            {
                sarfasl.OrganSarfasls = new List<OrganSarfaslsResponse>();
                sarfasl.SumSahmiehCountDedicated = 0;
            }

            // Sahmie stats
            if (sahmieGroups.TryGetValue(sarfasl.Id, out var sahmieInfo))
            {
                sarfasl.SumSahmiehRegistered = sahmieInfo.Total;
                sarfasl.SumRegisteredInKarevan = sahmieInfo.RegisteredInKarevan;
            }
            else
            {
                sarfasl.SumSahmiehRegistered = 0;
                sarfasl.SumRegisteredInKarevan = 0;
            }
        }

        var result = new DataResult<List<GetSarfaslsResponse>>
        {
            TotalCount = baseSarfasls.Count,
            Data = baseSarfasls
                .Skip(query.PageSize * (query.PageNumber - 1))
                .Take(query.PageSize)
                .ToList()
        };

        return result;

        #endregion
    }
    #endregion

    #region GetSarfaslsForExcelAsync
    public async Task<DataResult<List<GetSarfaslsForExcelResponse>>> GetSarfaslsForExcelAsync(GetSarfaslsForExcelQuery query)
    {
        #region ReFactored
        var baseSarfasls = (from s in _dbContext.Sarfasls
                            join subperiods in _dbContext.SubPeriods on s.SubPeriodId equals subperiods.Id into subp
                            from sp in subp.DefaultIfEmpty()
                            join periods in _dbContext.Periods on sp.PeriodId equals periods.Id into period
                            from p in period.DefaultIfEmpty()
                            join organs in _dbContext.Organs on s.OrganId equals organs.Id into organ
                            from o in organ.DefaultIfEmpty()
                            join users in _dbContext.Users on s.ManagerUserId equals users.Id into user
                            from u in user.DefaultIfEmpty()
                            where !s.IsDeleted && !sp.IsDeleted && !p.IsDeleted && !o.IsDeleted
                                  && (query.Title == null || s.Title.Contains(query.Title))
                                  && (query.SubPeriodId == null || s.SubPeriodId == query.SubPeriodId)
                                  && (query.OrganId == null || s.OrganId == query.OrganId)
                                  && (query.TypeRegister == null || s.TypeRegistry == (TypeRegister)query.TypeRegister)
                                  && (query.PeriodId == null || sp.PeriodId == query.PeriodId)
                            select new GetSarfaslsForExcelResponse
                            {
                                Id = s.Id,
                                Title = s.Title,
                                IsActive = s.IsActive,
                                ManagerUser = new Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsForExcel.userForExcel
                                {
                                    FirstName = u.FirstName,
                                    LastName = u.LastName,
                                    MobileNo = u.MobileNo,
                                    NationalCode = u.NationalCode
                                },
                                NotDispatchYears = s.NotDispatchYears,
                                SahmiehCount = s.SahmiehCount,
                                //TypeRegistry = s.TypeRegistry,
                                TypeRegistryTitle = s.TypeRegistryString,
                                OrganTitle = o.Title,
                                SubPeriodTitle = sp.Title,
                                IsFollowParent = s.IsFollowParent,
                                PeriodTitle = p.Title,
                                IsKarevanMandetory = s.IsKarevanMandetory
                            }).ToList();

        var sarfaslIds = baseSarfasls.Select(s => s.Id).ToList();

        // --------------------
        // OrganSarfasls Batch
        // --------------------
        var organSarfaslsMap = (from os in _dbContext.OrganSarfasls
                                join o in _dbContext.Organs on os.OrganId equals o.Id
                                join s in _dbContext.Sarfasls on os.SarfaslId equals s.Id
                                join p in _dbContext.Provinces on o.ProvinceId equals p.Id
                                join u in _dbContext.Users on os.ManagerUserId equals u.Id
                                where !os.IsDeleted && !o.IsDeleted && sarfaslIds.Contains(os.SarfaslId)
                                select new
                                {
                                    os.SarfaslId,
                                    Item = new OrganSarfaslsForExcelResponse
                                    {
                                        ProvinceTitle = p.Title,
                                        SahmiehCount = os.SahmiehCount,
                                        ManagerUserName = string.Concat(u.FirstName, " ", u.LastName),
                                        SarfaslTitle = s.Title,
                                        OrganTitle = o.Title
                                    }
                                })
             .GroupBy(x => x.SarfaslId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Item).ToList());

        // --------------------
        // Sahmies Batch
        // --------------------
        var sahmieGroups = _dbContext.Sahmies
            .Where(s => sarfaslIds.Contains(s.SarfaslId))
            .GroupBy(s => s.SarfaslId)
            .Select(g => new
            {
                SarfaslId = g.Key,
                Total = g.Count(),
                RegisteredInKarevan = g.Where(s => s.KarevanDetail != "").Count()
            })
            .ToList()
            .ToDictionary(g => g.SarfaslId);

        // --------------------
        // Final Aggregation
        // --------------------
        foreach (var sarfasl in baseSarfasls)
        {
            // OrganSarfasls
            if (organSarfaslsMap.TryGetValue(sarfasl.Id, out var organList))
            {
                sarfasl.OrganSarfasls = organList;
                sarfasl.SumSahmiehCountDedicated = organList.Sum(x => x.SahmiehCount);
            }
            else
            {
                sarfasl.OrganSarfasls = new List<OrganSarfaslsForExcelResponse>();
                sarfasl.SumSahmiehCountDedicated = 0;
            }

            // Sahmie stats
            if (sahmieGroups.TryGetValue(sarfasl.Id, out var sahmieInfo))
            {
                sarfasl.SumSahmiehRegistered = sahmieInfo.Total;
                sarfasl.SumRegisteredInKarevan = sahmieInfo.RegisteredInKarevan;
            }
            else
            {
                sarfasl.SumSahmiehRegistered = 0;
                sarfasl.SumRegisteredInKarevan = 0;
            }
        }

        var result = new DataResult<List<GetSarfaslsForExcelResponse>>
        {
            TotalCount = baseSarfasls.Count,
            Data = baseSarfasls.ToList()
        };

        return result;

        #endregion
    }
    #endregion

    #endregion

    #region OrganSarfasl 

    #region GetOrganSarfaslByIdAsync
    public async Task<GetOrganSarfaslByIdResponse> GetOrganSarfaslByIdAsync(long id)
    {
        var OrganSarfasl = from os in _dbContext.OrganSarfasls
                           join s in _dbContext.Sarfasls on os.SarfaslId equals s.Id
                           join sp in _dbContext.SubPeriods on s.SubPeriodId equals sp.Id
                           join p in _dbContext.Provinces on os.ProvinceId equals p.Id
                           join o in _dbContext.Organs on os.OrganId equals o.Id
                           join user in _dbContext.Users on os.ManagerUserId equals user.Id
                           where !os.IsDeleted && !p.IsDeleted && !o.IsDeleted && !sp.IsDeleted && !s.IsDeleted && os.Id == id
                           select new GetOrganSarfaslByIdResponse()
                           {
                               Id = os.Id,
                               OrganId = os.OrganId,
                               PeriodId = sp.PeriodId,
                               SubPeriodId = sp.Id,
                               ProvinceId = os.ProvinceId,
                               SahmiehCount = os.SahmiehCount,
                               ManagerUser = new getOrganSarfaslUser()
                               { Id = os.ManagerUserId, FirstName = user.FirstName, LastName = user.LastName, MobileNo = user.MobileNo, NationalCode = user.NationalCode },
                               SarfaslId = os.SarfaslId,
                               ProvinceTitle = p.Title,
                               OrganTitle = o.Title
                           };

        return OrganSarfasl.FirstOrDefault();
    }

    #endregion

    #region GetOrganSarfaslsAsync
    public async Task<DataResult<List<GetOrganSarfaslsResponse>>> GetOrganSarfaslsAsync(GetOrganSarfaslsQuery query)
    {
        var organSarfasls = await (from os in _dbContext.OrganSarfasls
                                   join o in _dbContext.Organs on os.OrganId equals o.Id
                                   join p in _dbContext.Provinces on os.ProvinceId equals p.Id
                                   join s in _dbContext.Sarfasls on os.SarfaslId equals s.Id
                                   where (!os.IsDeleted && !o.IsDeleted && !p.IsDeleted && !s.IsDeleted && os.OrganId == query.OrganId
                                          && (query.SarfaslId == null || os.SarfaslId == query.SarfaslId)
                                          && (query.ProvinceId == null || os.ProvinceId == query.ProvinceId))
                                   select new GetOrganSarfaslsResponse()
                                   {
                                       Id = os.Id,
                                       OrganId = os.OrganId,
                                       OrganTitle = o.Title,
                                       ProvinceId = os.ProvinceId,
                                       ProvinceTitle = p.Title,
                                       SahmiehCount = os.SahmiehCount,
                                       ManagerUserId = os.ManagerUserId,
                                       SarfaslId = os.SarfaslId,
                                       SarfaslTitle = s.Title,
                                   })
            .ToListAsync();


        foreach (var organSarfasl in organSarfasls)
        {
            var listSahmies = (from s in _dbContext.Sahmies
                               join os in _dbContext.OrganSarfasls on s.OrganSarfaslId equals os.Id
                               where !os.IsDeleted && !s.IsDeleted
                               /*&& os.Id == organSarfasl.Id */&& os.ProvinceId == organSarfasl.ProvinceId && s.SarfaslId == organSarfasl.SarfaslId && os.OrganId == organSarfasl.OrganId
                               select new
                               {
                                   sahmieId = s.Id,
                                   isRegisretedInkarevan = s.KarevanDetail != ""
                               }).ToList();
            organSarfasl.SumSahmiehRegistered = listSahmies.Count();
            organSarfasl.SumRegisteredInKarevan = listSahmies.Where(s => s.isRegisretedInkarevan).Count();
        }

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