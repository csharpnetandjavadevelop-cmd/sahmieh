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
using Maad.Utilities.DateTimes;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.GetSahmiesByNationalCode;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmiesForExcel;
using SingelWindow.CompletionInfo.GrpcClientService.protos.CompletionInfoUmrah;
using Sahmie.Core.Domain.Common.Enums.MaritalStatus;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.ReportSahmies;
using Sahmie.Core.Domain.Periods.Entities;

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
        var sahmies = await (from s in _dbContext.Sahmies
                             join period in _dbContext.Periods on s.PeriodId equals period.Id into per
                             from p in per.DefaultIfEmpty()
                             join subPeriod in _dbContext.SubPeriods on s.SubPeriodId equals subPeriod.Id into subPer
                             from sp in subPer.DefaultIfEmpty()
                             join sarfasl in _dbContext.Sarfasls on s.SarfaslId equals sarfasl.Id into sar
                             from sarf in sar.DefaultIfEmpty()
                             join ci in _dbContext.Cities on s.CityDispatchId equals ci.Id
                             join pr in _dbContext.Provinces on ci.ProvinceId equals pr.Id
                             join o in _dbContext.Organs on sarf.OrganId equals o.Id
                             where (!s.IsDeleted && !p.IsDeleted && !sp.IsDeleted && !sarf.IsDeleted && !o.IsDeleted
                                     && (query.SarfaslId == null || s.SarfaslId == query.SarfaslId)
                                     && (query.Id == null || s.Id == query.Id)
                                     && (string.IsNullOrEmpty(query.NationalCode) || s.NationalCode == query.NationalCode))
                                     && p.Type == (PeriodType)query.PeriodTypeId
                                     && pr.Id == query.ProvinceId
                                     && (query.OrganId == null || sarf.OrganId == query.OrganId)
                             select new GetSahmiesResponse()
                             {
                                 Id = s.Id,
                                 PeriodId = s.PeriodId,
                                 PeriodTitle = p.Title,
                                 SarfaslId = s.SarfaslId,
                                 SarfaslTitle = sarf.Title,
                                 SubPeriodId = s.SubPeriodId,
                                 SubPeriodTitle = sp.Title,
                                 OrganSarfaslId = s.OrganSarfaslId,
                                 SanadNumber = s.SanadNumber,
                                 PostalCode = s.PostalCode,
                                 NationalCode = s.NationalCode,
                                 FirstName = s.FirstName,
                                 LastName = s.LastName,
                                 Address = s.Address,
                                 BirthDate = s.BirthDate,
                                 CityBirthPlaceId = s.CityBirthPlaceId,
                                 CityDispatchId = s.CityDispatchId,
                                 FatherName = s.FatherName,
                                 //Iban = s.Iban,
                                 Mobile = s.Mobile,
                                 //IsRegisteredInKarevan = s.IsRegisteredInKarevan,
                                 KarevanDetail = s.KarevanDetail,
                                 KargroupId = s.KargroupId,
                                 NationalCodeFollower = s.NationalCodeFollower,
                                 SanadNumberFollower = s.SanadNumberFollower,
                                 BirthDateShamsi = s.BirthDate.ToShortPersianDateString(),
                                 CityDispatchTitle = ci.Title,
                                 ProvinceBirthPlaceId = ci.ProvinceId,
                                 OrganTitle = o.Title,
                                 ProvinecTitle = pr.Title,
                                 SahmieCreatePersianDate = s.CreatedDateTime.ToShortPersianDateString(),
                                 TypeRegister = sarf.TypeRegistryString,
                                 Religion = s.ReligionString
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

    #region ReportSahmiesAsync
    public async Task<DataResult<List<ReportSahmiesResponse>>> ReportSahmiesAsync(ReportSahmiesQuery query)
    {
        var sahmies = await (from s in _dbContext.Sahmies
                             join period in _dbContext.Periods on s.PeriodId equals period.Id into per
                             from p in per.DefaultIfEmpty()
                             join subPeriod in _dbContext.SubPeriods on s.SubPeriodId equals subPeriod.Id into subPer
                             from sp in subPer.DefaultIfEmpty()
                             join sarfasl in _dbContext.Sarfasls on s.SarfaslId equals sarfasl.Id into sar
                             from sarf in sar.DefaultIfEmpty()
                             join ci in _dbContext.Cities on s.CityDispatchId equals ci.Id
                             join pr in _dbContext.Provinces on ci.ProvinceId equals pr.Id
                             join o in _dbContext.Organs on sarf.OrganId equals o.Id
                             where (!s.IsDeleted && !p.IsDeleted && !sp.IsDeleted && !sarf.IsDeleted && !o.IsDeleted
                                     && (query.SarfaslId == null || s.SarfaslId == query.SarfaslId)
                                     && (string.IsNullOrEmpty(query.NationalCode) || s.NationalCode == query.NationalCode))
                                     && p.Type == (PeriodType)query.PeriodTypeId
                                     && (query.OrganId == null || sarf.OrganId == query.OrganId)
                             select new ReportSahmiesResponse()
                             {
                                 Id = s.Id,
                                 PeriodId = s.PeriodId,
                                 PeriodTitle = p.Title,
                                 SarfaslId = s.SarfaslId,
                                 SarfaslTitle = sarf.Title,
                                 SubPeriodId = s.SubPeriodId,
                                 SubPeriodTitle = sp.Title,
                                 OrganSarfaslId = s.OrganSarfaslId,
                                 SanadNumber = s.SanadNumber,
                                 PostalCode = s.PostalCode,
                                 NationalCode = s.NationalCode,
                                 FirstName = s.FirstName,
                                 LastName = s.LastName,
                                 Address = s.Address,
                                 BirthDate = s.BirthDate,
                                 CityBirthPlaceId = s.CityBirthPlaceId,
                                 CityDispatchId = s.CityDispatchId,
                                 FatherName = s.FatherName,
                                 //Iban = s.Iban,
                                 Mobile = s.Mobile,
                                 //IsRegisteredInKarevan = s.IsRegisteredInKarevan,
                                 KarevanDetail = s.KarevanDetail,
                                 KargroupId = s.KargroupId,
                                 NationalCodeFollower = s.NationalCodeFollower,
                                 SanadNumberFollower = s.SanadNumberFollower,
                                 BirthDateShamsi = s.BirthDate.ToShortPersianDateString(),
                                 CityDispatchTitle = ci.Title,
                                 ProvinceBirthPlaceId = ci.ProvinceId,
                                 OrganTitle = o.Title,
                                 ProvinecTitle = pr.Title,
                                 SahmieCreatePersianDate = s.CreatedDateTime.ToShortPersianDateString(),
                                 TypeRegister = sarf.TypeRegistryString,
                                 Religion = s.ReligionString
                             })
        .ToListAsync();

        var cnt = sahmies.Count();

        var res = new DataResult<List<ReportSahmiesResponse>>()
        {
            Data = sahmies.Skip(query.PageSize * (query.PageNumber - 1)).Take(query.PageSize).ToList(),
            TotalCount = cnt
        };

        return res;
    }

    #endregion

    #region GetSahmiesForExcelAsync
    public async Task<DataResult<List<GetSahmiesForExcelResponse>>> GetSahmiesForExcelAsync(GetSahmiesForExcelQuery query)
    {
        var sahmies = await (from s in _dbContext.Sahmies
                             join period in _dbContext.Periods on s.PeriodId equals period.Id into per
                             from p in per.DefaultIfEmpty()
                             join subPeriod in _dbContext.SubPeriods on s.SubPeriodId equals subPeriod.Id into subPer
                             from sp in subPer.DefaultIfEmpty()
                             join sarfasl in _dbContext.Sarfasls on s.SarfaslId equals sarfasl.Id into sar
                             from sarf in sar.DefaultIfEmpty()
                             join ci in _dbContext.Cities on s.CityDispatchId equals ci.Id
                             join pr in _dbContext.Provinces on ci.ProvinceId equals pr.Id
                             join o in _dbContext.Organs on sarf.OrganId equals o.Id
                             where (!s.IsDeleted && !p.IsDeleted && !sp.IsDeleted && !sarf.IsDeleted && !o.IsDeleted
                                     && (query.SarfaslId == null || s.SarfaslId == query.SarfaslId)
                                     && (string.IsNullOrEmpty(query.NationalCode) || s.NationalCode == query.NationalCode))
                                     && p.Type == (PeriodType)query.PeriodTypeId
                             select new GetSahmiesForExcelResponse()
                             {
                                 //Id = s.Id,
                                 //PeriodId = s.PeriodId,
                                 PeriodTitle = p.Title,
                                 //SarfaslId = s.SarfaslId,
                                 SarfaslTitle = sarf.Title,
                                 //SubPeriodId = s.SubPeriodId,
                                 SubPeriodTitle = sp.Title,
                                 //OrganSarfaslId = s.OrganSarfaslId,
                                 SanadNumber = s.SanadNumber,
                                 PostalCode = s.PostalCode,
                                 NationalCode = s.NationalCode,
                                 FirstName = s.FirstName,
                                 LastName = s.LastName,
                                 Address = s.Address,
                                 BirthDate = s.BirthDate,
                                 //CityBirthPlaceId = s.CityBirthPlaceId,
                                 //CityDispatchId = s.CityDispatchId,
                                 FatherName = s.FatherName,
                                 //Iban = s.Iban,
                                 Mobile = s.Mobile,
                                 //IsRegisteredInKarevan = s.IsRegisteredInKarevan,
                                 KarevanDetail = s.KarevanDetail,
                                 //KargroupId = s.KargroupId,
                                 NationalCodeFollower = s.NationalCodeFollower,
                                 SanadNumberFollower = s.SanadNumberFollower,
                                 BirthDateShamsi = s.BirthDate.ToShortPersianDateString(),
                                 CityDispatchTitle = ci.Title,
                                 //ProvinceBirthPlaceId = ci.ProvinceId,
                                 OrganTitle = o.Title,
                                 ProvinecTitle = pr.Title,
                                 SahmieCreatePersianDate = s.CreatedDateTime.ToShortPersianDateString(),
                                 TypeRegister = sarf.TypeRegistryString,
                                 Religion = s.ReligionString
                             })
        .ToListAsync();

        var cnt = sahmies.Count();

        var res = new DataResult<List<GetSahmiesForExcelResponse>>()
        {
            Data = sahmies.ToList(),
            TotalCount = cnt
        };

        return res;
    }

    #endregion

    #region GetSahmiesByNationalCodeAsync

    public async Task<GetSahmieByNationalCodeResponce> GetSahmiesByNationalCodeAsync(GetSahmieByNationalCodeQuery query)
    {
        var sahmiesquery = (from s in _dbContext.Sahmies.AsNoTracking()
                            join period in _dbContext.Periods.AsNoTracking() on s.PeriodId equals period.Id into per
                            from p in per.DefaultIfEmpty()
                            join subPeriod in _dbContext.SubPeriods.AsNoTracking() on s.SubPeriodId equals subPeriod.Id into subPer
                            from sp in subPer.DefaultIfEmpty()
                            join sarfasl in _dbContext.Sarfasls.AsNoTracking() on s.SarfaslId equals sarfasl.Id into sar
                            from sarf in sar.DefaultIfEmpty()
                            join ci in _dbContext.Cities.AsNoTracking() on s.CityDispatchId equals ci.Id
                            where (s.NationalCode == query.NationalCode && !s.IsDeleted && !p.IsDeleted && !sp.IsDeleted && !sarf.IsDeleted)
                            select new GetSahmieByNationalCodeResponce()
                            {

                                PeriodId = s.PeriodId,
                                PeriodTitle = p.Title,
                                SarfaslId = s.SarfaslId,
                                SarfaslTitle = sarf.Title,
                                SubPeriodId = s.SubPeriodId,
                                SubPeriodTitle = sp.Title,
                                OrganSarfaslId = s.OrganSarfaslId,
                                SanadNumber = s.SanadNumber,
                                PostalCode = s.PostalCode,
                                NationalCode = s.NationalCode,
                                FirstName = s.FirstName,
                                LastName = s.LastName,
                                Address = s.Address,
                                BirthDate = s.BirthDate,
                                CityBirthPlaceId = s.CityBirthPlaceId,
                                CityDispatchId = s.CityDispatchId,
                                FatherName = s.FatherName,
                                Mobile = s.Mobile,
                                //IsRegisteredInKarevan = s.IsRegisteredInKarevan,
                                KarevanDetail = s.KarevanDetail,
                                KargroupId = s.KargroupId,
                                NationalCodeFollower = s.NationalCodeFollower,
                                SanadNumberFollower = s.SanadNumberFollower,
                                BirthDateShamsi = s.BirthDate.ToShortDateString(),
                                CityDispatchTitle = ci.Title,
                                ProvinceBirthPlaceId = ci.ProvinceId,
                                Religion = s.ReligionString
                            });
        return await sahmiesquery.AsSplitQuery().SingleOrDefaultAsync();
    }
    #endregion

    #region GetSahmieByIdAsync
    public async Task<GetSahmieByIdResponse> GetSahmieByIdAsync(long id)
    {
        var sahmie = await (from q in _dbContext.Sahmies.AsNoTracking()
                            join ci in _dbContext.Cities on q.CityBirthPlaceId equals ci.Id
                            where !q.IsDeleted && q.Id == id
                            select new GetSahmieByIdResponse()
                            {
                                Id = q.Id,
                                PeriodId = q.PeriodId,
                                SarfaslId = q.SarfaslId,
                                SubPeriodId = q.SubPeriodId,
                                OrganSarfalId = q.OrganSarfaslId,
                                SanadNumber = q.SanadNumber,
                                PostalCode = q.PostalCode,
                                NationalCode = q.NationalCode,
                                FirstName = q.FirstName,
                                LastName = q.LastName,
                                Address = q.Address,
                                BirthDate = q.BirthDate,
                                CityBirthPlaceId = q.CityBirthPlaceId,
                                CityDispatchId = q.CityDispatchId,
                                FatherName = q.FatherName,
                                //Iban = q.Iban,
                                MobileNumber = q.Mobile,
                                //IsRegisteredInKarevan = q.IsRegisteredInKarevan,
                                KarevanDetail = q.KarevanDetail,
                                KargroupId = q.KargroupId,
                                NationalCodeFollower = q.NationalCodeFollower,
                                SanadNumberFollower = q.SanadNumberFollower,
                                BirthDateShamsi = q.BirthDate.ToShortPersianDateString(),
                                ProvinceBirthPlaceId = ci.ProvinceId,
                                JobId = q.JobId,
                                EducationId = q.EducationId,
                                MaritalStatus = (MaritalStatus)q.MaritalStatus,
                                Religion = q.ReligionString,
                                ReligionId = (byte)q.Religion
                            })
                            .FirstOrDefaultAsync();

        return sahmie;
    }

    #endregion

    #endregion

}