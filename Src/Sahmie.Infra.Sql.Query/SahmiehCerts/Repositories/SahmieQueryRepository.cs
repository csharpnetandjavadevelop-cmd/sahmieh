using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Core.Contract.Organs.Queries;
using Microsoft.EntityFrameworkCore;
using Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrganByTitle;
using Sahmie.Core.RequestResponse.Organs.Queries.Organ.GetOrganById;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;

namespace Sahmie.Infra.Sql.Query.SahmiehCerts.Repositories;

public class SahmieQueryRepository : BaseQueryRepository<SahmieQueryDbContext>, ISahmieQueryRepository
{
    #region DI & Ctor
    public SahmieQueryRepository(SahmieQueryDbContext dbContext) : base(dbContext)
    {
    }
    #endregion

    #region Sahmie
     
    #region GetSahmiesAsync
    public async Task<List<GetSahmiesResponse>> GetSahmiesAsync()
    {
        var list = await _dbContext.Sahmies
            .AsNoTracking()
            //.Where(q => q.Deleted == false)
            .Select(q => new GetSahmiesResponse()
            {
                Id = q.Id,
                PeriodId=q.PeriodId,
                SarfaslId=q.SarfaslId,
                SubPeriodId=q.SubPeriodId,
                OrganSarfalId=q.OrganSarfalId,
                SanadNumber=q.SanadNumber,
                PostalCode=q.PostalCode,
                NationalCode=q.NationalCode,
                FullName=q.FullName,
                Address=q.Address,
                BirthDate=q.BirthDate,
                CityBirthPlaceId=q.CityBirthPlaceId,
                CityDispatchId=q.CityDispatchId,
                FatherName=q.FatherName,
                Iban = q.Iban,
                Mobile = q.Mobile
            })
            .ToListAsync();

        return list;
    }
    #endregion

    #region GetSahmieByIdAsync
    public async Task<GetSahmieByIdResponse> GetSahmieByIdAsync(long id)
    {
        var sahmie = await _dbContext.Sahmies
            .AsNoTracking()
            .Where(q => /*q.Deleted == false &&*/ q.Id == id)
            .Select(q => new GetSahmieByIdResponse()
            {
                Id = q.Id,
                PeriodId = q.PeriodId,
                SarfaslId = q.SarfaslId,
                SubPeriodId = q.SubPeriodId,
                OrganSarfalId = q.OrganSarfalId,
                SanadNumber = q.SanadNumber,
                PostalCode = q.PostalCode,
                NationalCode = q.NationalCode,
                FullName = q.FullName,
                Address = q.Address,
                BirthDate = q.BirthDate,
                CityBirthPlaceId = q.CityBirthPlaceId,
                CityDispatchId = q.CityDispatchId,
                FatherName = q.FatherName,
                Iban = q.Iban,
                Mobile = q.Mobile
            })
            .FirstOrDefaultAsync();

        return sahmie;
    }

    #endregion

    #endregion

}