using Maad.Infra.Data.Sql.Commands;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.SahmiehCerts.Commands;
using Sahmie.Core.Contract.SahmiehCerts.DomainServices.GetSahmieGraph;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.SahmiehCerts.Entities;
using Sahmie.Infra.Sql.Command.Common;

namespace Sahmie.Infra.Sql.Command.SahmiehCerts.Repositories
{
    public class SahmieCommandRepository : BaseCommandRepository<SahmieCertificate, SahmieCommandDbContext>, ISahmieCommandRepository
    {
        //private readonly ICacheAdapter _cacheAdapter;
        //private readonly CacheKeys _cacheKeys;
        public SahmieCommandRepository(SahmieCommandDbContext dbContext/*, ICacheAdapter cacheAdapter, CacheKeys cacheKeys*/) : base(dbContext)
        {
            //_cacheAdapter = cacheAdapter;
            //_cacheKeys = cacheKeys;
        }

        public async Task<SahmieCertificate?> GetGraph(GetSahmieGraphInputModel model)
        {
            var query = _dbContext.Sahmies
                .Where(s => !s.IsDeleted)
                .AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(s => s.Id == model.Id);
            if (model.BusinessId != null)
                query = query.Where(s => s.BusinessId == model.BusinessId);
            if (model.SarfaslId != null)
                query = query.Where(s => s.SarfaslId == model.SarfaslId);
            if (model.OrganSarfalId != null)
                query = query.Where(s => s.OrganSarfaslId == model.OrganSarfalId);

            if (model.SubPeriodId != null)
                query = query.Where(s => s.SubPeriodId == model.SubPeriodId);
            //if (model.Iban != null)
            //    query = query.Where(s => s.Iban == model.Iban);
            if (model.Mobile != null)
                query = query.Where(s => s.Mobile.Value == model.Mobile.Value);

            if (model.NationalCode != null)
                query = query.Where(s => s.NationalCode.Value == model.NationalCode.Value);
            if (model.Address != null)
                query = query.Where(s => s.Address == model.Address);
            if (model.BirthDate != null)
                query = query.Where(s => s.BirthDate == model.BirthDate);

            if (model.CityBirthPlaceId != null)
                query = query.Where(s => s.CityBirthPlaceId == model.CityBirthPlaceId);
            if (model.CityDispatchId != null)
                query = query.Where(s => s.CityDispatchId == model.CityDispatchId);
            if (model.FatherName != null)
                query = query.Where(s => s.FatherName.Value == model.FatherName.Value);

            if (model.FullName != null)
                query = query.Where(s => s.FullName.FirstName == model.FullName.FirstName);
            
            if (model.FullName != null)
                query = query.Where(s => s.FullName.LastName == model.FullName.LastName);
            
            if (model.PeriodId != null)
                query = query.Where(s => s.PeriodId == model.PeriodId);
            if (model.PostalCode != null)
                query = query.Where(s => s.PostalCode.Value == model.PostalCode.Value);

            if (model.SanadNumber != null)
                query = query.Where(s => s.SanadNumber == model.SanadNumber);

            if (model.InviteNo != null)
                query = query.Where(s => s.InviteNo == model.InviteNo);


            return await query.AsSplitQuery().FirstOrDefaultAsync();
        }

    }
}
