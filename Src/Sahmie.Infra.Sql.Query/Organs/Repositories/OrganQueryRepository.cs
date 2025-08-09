using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Core.Contract.Organs.Queries;
using Microsoft.EntityFrameworkCore;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganByTitle;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.RequestResponse.Organs.Queries.TypesOrgans.GetTypesOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgansDropDown;

namespace Sahmie.Infra.Sql.Query.Organs.Repositories;

public class OrganQueryRepository : BaseQueryRepository<SahmieQueryDbContext>, IOrganQueryRepository
{
    #region DI & Ctor
    public OrganQueryRepository(SahmieQueryDbContext dbContext) : base(dbContext)
    {
    }
    #endregion

    #region Organ


    #region GetOrganByTitle

    public async Task<GetOrganByTitleResponse> GetOrganByTitleAsync(string title)
    {
        var Organ = await _dbContext.Organs
            .AsNoTracking()
            .Where(q => q.IsDeleted == false && q.Title == title)
            .Select(q => new GetOrganByTitleResponse()
            {
                Id = q.Id,
                Title = q.Title,
                Description = q.Description,
                IsWebService = q.IsWebService,
                ProvinceId = q.ProvinceId,
                TypeOrganTitle = q.TypeOrgan.Title
            })
            .FirstOrDefaultAsync();

        return Organ;
    }

    #endregion

    #region GetOrgansAsync
    public async Task<DataResult<List<GetOrgansResponse>>> GetOrgansAsync(GetOrgansQuery query)
    {
        var list = from o in _dbContext.Organs
                       //join p in _dbContext.Provinces on o.ProvinceId equals p.Id
                   where o.IsDeleted == false
                   select new GetOrgansResponse()
                   {
                       Id = o.Id,
                       Title = o.Title,
                       Description = o.Description,
                       IsWebService = o.IsWebService,
                       ProvinceId = o.ProvinceId,
                       TypeOrgan = o.TypeOrgan.Description,
                       TypeOrganId = o.TypeOrgan.Id,
                       //ProvinceTitle = p.Title
                   };

        var res = new DataResult<List<GetOrgansResponse>>()
        {
            TotalCount = list.Count(),
            Data = list.Skip(query.PageSize * (query.PageNumber - 1)).Take(query.PageSize).ToList(),
        };
        return res;
    }
    #endregion

    #region GetOrgansValueLabelAsync
    public async Task<List<GetOrgansDropDownResponse>> GetOrgansValueLabelAsync(GetOrgansDropDownQuery query)
    {
        var list = from o in _dbContext.Organs
                       //join p in _dbContext.Provinces on o.ProvinceId equals p.Id
                   where o.IsDeleted == false
                   select new GetOrgansDropDownResponse()
                   {
                       Value = o.Id,
                       Label = o.Title,
                   };
        return list.ToList();
    }
    #endregion

    #region GetTypesOrgansAsync
    public async Task<List<GetTypesOrgansResponse>> GetTypesOrgansAsync(GetTypesOrgansQuery query)
    {
        var list = await _dbContext.TypesOrgans
            .AsNoTracking()
            .Where(q => (query.Id == null || q.Id == query.Id) && (string.IsNullOrEmpty(query.Title) || query.Title == query.Title))
            .Select(q => new GetTypesOrgansResponse()
            {
                value = q.Id,
                Label = q.Description
            })
            .ToListAsync();
        return list;
    }
    #endregion

    #region GetOrganByIdAsync
    public async Task<GetOrganByIdResponse> GetOrganByIdAsync(long id)
    {
        var Organ = from o in _dbContext.Organs
                    join pr in _dbContext.Provinces on o.ProvinceId equals pr.Id into pro
                    from p in pro.DefaultIfEmpty()
                    //join to in _dbContext.TypesOrgans on o.TypeOrganId equals to.Id
                    where !o.IsDeleted && o.Id == id
                    select new GetOrganByIdResponse
                    {
                        Id = o.Id,
                        Title = o.Title,
                        Description = o.Description,
                        IsWebService = o.IsWebService,
                        ProvinceId = o.ProvinceId,
                        TypeOrganId = o.TypeOrgan.Id,
                        TypeOrganTitle = o.TypeOrgan.Description,
                        TypeOrganEngTitle = o.TypeOrgan.Title,
                        ProvinceTitle = p.Title
                    };


        return Organ.FirstOrDefault();
    }

    #endregion

    #endregion

}