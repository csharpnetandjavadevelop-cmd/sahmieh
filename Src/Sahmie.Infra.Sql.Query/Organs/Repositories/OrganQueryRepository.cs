using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Core.Contract.Organs.Queries;
using Microsoft.EntityFrameworkCore;
using Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrganByTitle;
using Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrganById;
using Sahmie.Core.Domain.Organs.Entities;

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
            .Where(q => q.Deleted == false && q.Title == title)
            .Select(q => new GetOrganByTitleResponse()
            {
                Id = q.Id,
                Title = q.Title,
                Description = q.Description,
                IsWebService = q.IsWebService,
                ProvinceId = q.ProvinceId,
                TypeOrgan = q.TypeOrgan
            })
            .FirstOrDefaultAsync();

        return Organ;
    }

    #endregion

    #region GetOrgansAsync
    public async Task<List<GetOrgansResponse>> GetOrgansAsync()
    {
        var list = await _dbContext.Organs
            .AsNoTracking()
            .Where(q => q.Deleted == false)
            .Select(q => new GetOrgansResponse()
            {
                Id = q.Id,
                Title = q.Title,
                Description = q.Description,
                IsWebService = q.IsWebService,
                ProvinceId = q.ProvinceId,
                TypeOrgan = q.TypeOrgan
            })
            .ToListAsync();

        return list;
    }
    #endregion

    #region GetOrganByIdAsync
    public async Task<GetOrganByIdResponse> GetOrganByIdAsync(long id)
    {
        var Organ = await _dbContext.Organs
            .AsNoTracking()
            .Where(q => q.Deleted == false && q.Id == id)
            .Select(q => new GetOrganByIdResponse()
            {
                Id = q.Id,
                Title = q.Title,
                Description = q.Description,
                IsWebService = q.IsWebService,
                ProvinceId = q.ProvinceId,
                TypeOrgan = q.TypeOrgan
            })
            .FirstOrDefaultAsync();

        return Organ;
    }

    #endregion

    #endregion

}