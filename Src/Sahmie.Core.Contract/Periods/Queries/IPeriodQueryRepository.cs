using Maad.Core.ApplicationServices.Queries;
using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslsBySarfaslId;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriods;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsByPeriodId;

namespace Sahmie.Core.Contract.Periods.Queries
{
    public interface IPeriodQueryRepository : IQueryRepository
    {
        #region Period
        Task<GetPeriodByTitleResponse> GetPeriodByTitleAsync(string title);
        Task<GetPeriodByIdResponse> GetPeriodByIdAsync(long id);
        Task<List<GetPeriodsResponse>> GetPeriodsAsync();
        #endregion

        #region SubPeriod
        Task<GetSubPeriodByIdResponse> GetSubPeriodByIdAsync(long id);
        Task<GetSubPeriodByTitleResponse> GetSubPeriodByTitleAsync(string title);
        Task<List<GetSubPeriodsByPeriodIdResponse>> GetSubPeriodsByPeriodIdAsync(long periodId);
        #endregion

        #region Sarfasl
        Task<GetSarfaslByIdResponse> GetSarfaslByIdAsync(long id);
        Task<GetSarfaslByTitleResponse> GetSarfaslByTitleAsync(string title);
        Task<List<GetSarfaslsBySubPeriodIdResponse>> GetSarfaslsBySubPeriodIdAsync(long subPeriodId);
        #endregion

        #region OrganSarfasl
        Task<GetOrganSarfaslByIdResponse> GetOrganSarfaslByIdAsync(long id);
        Task<List<GetOrganSarfaslsBySarfaslIdResponse>> GetOrganSarfaslsBySarfaslIdAsync(long sarfaslId);

        #endregion
    }
}
