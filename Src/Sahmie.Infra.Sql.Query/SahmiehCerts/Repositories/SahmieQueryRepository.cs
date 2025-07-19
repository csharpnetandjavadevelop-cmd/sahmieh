using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Common;
using Sahmie.Core.Contract.Organs.Queries;
using Microsoft.EntityFrameworkCore;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrgans;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganByTitle;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriods;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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
    public async Task<DataResult<List<GetSahmiesResponse>>> GetSahmiesAsync(GetSahmiesQuery query)
    {
        var sahmies = await _dbContext.Sahmies
            .AsNoTracking()
            //.Where(q => q.Deleted == false)
            .Select(q => new GetSahmiesResponse()
            {
                Id = q.Id,
                PeriodId = q.PeriodId,
                SarfaslId = q.SarfaslId,
                SubPeriodId = q.SubPeriodId,
                OrganSarfalId = q.OrganSarfalId,
                SanadNumber = q.SanadNumber,
                PostalCode = PostalCode.FromString(q.PostalCode),
                NationalCode = NationalCode.FromString(q.NationalCode),
                FullName = FullName.FromString(q.FirstName, q.LastName),
                Address = q.Address,
                BirthDate = q.BirthDate,
                CityBirthPlaceId = q.CityBirthPlaceId,
                CityDispatchId = q.CityDispatchId,
                FatherName = q.FatherName,
                Iban = q.Iban,
                Mobile = Mobile.FromString(q.Mobile),
                IsRegisteredInKarevan = q.IsRegisteredInKarevan,
                KargroupId = q.KargroupId,
            })
        .ToListAsync();

        var cnt = sahmies.Count();

        var res = new DataResult<List<GetSahmiesResponse>>()
        {
            Data = sahmies.Skip(query.PageSize * (query.PageNumber - 1)).Take(query.PageSize).ToList(),
            TotalCount = cnt
        };

        return res;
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
                PostalCode = PostalCode.FromString(q.PostalCode),
                NationalCode = NationalCode.FromString(q.NationalCode),
                FullName = FullName.FromString(q.FirstName, q.LastName),
                Address = q.Address,
                BirthDate = q.BirthDate,
                CityBirthPlaceId = q.CityBirthPlaceId,
                CityDispatchId = q.CityDispatchId,
                FatherName = q.FatherName,
                Iban = q.Iban,
                Mobile = Mobile.FromString(q.Mobile),
                IsRegisteredInKarevan = q.IsRegisteredInKarevan,
                KargroupId = q.KargroupId
            })
            .FirstOrDefaultAsync();

        return sahmie;
    }

    #endregion

    #endregion

}