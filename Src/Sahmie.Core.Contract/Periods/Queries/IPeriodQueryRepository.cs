using Maad.Core.ApplicationServices.Queries;
using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriods;
using Sahmie.Core.RequestResponse.Periods.Queries.Periods.GetPeriodsDropDown;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslById;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfasls;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsByOrganIdDropDown;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsBySubPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.Sarfasl.GetSarfaslsForExcel;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodById;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodByTitle;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsByPeriodId;
using Sahmie.Core.RequestResponse.Periods.Queries.SubPeriods.GetSubPeriodsDropDown;

namespace Sahmie.Core.Contract.Periods.Queries
{
    public interface IPeriodQueryRepository : IQueryRepository
    {
        #region Period
        Task<GetPeriodByTitleResponse> GetPeriodByTitleAsync(string title);
        Task<GetPeriodByIdResponse> GetPeriodByIdAsync(long id);
        Task<DataResult<List<GetPeriodsResponse>>> GetPeriodsAsync(GetPeriodsQuery request);
        Task<List<GetPeriodsDropDownResponse>> GetPeriodsDropDownAsync(GetPeriodsDropDownQuery request);
        #endregion

        #region SubPeriod
        Task<GetSubPeriodByIdResponse> GetSubPeriodByIdAsync(long id);
        Task<GetSubPeriodByTitleResponse> GetSubPeriodByTitleAsync(string title);
        Task<List<GetSubPeriodsByPeriodIdResponse>> GetSubPeriodsByPeriodIdAsync(long periodId);
        Task<List<GetSubPeriodsDropDownResponse>> GetSubPeriodsDropDownAsync(GetSubPeriodsDropDownQuery request);
        #endregion

        #region Sarfasl
        Task<GetSarfaslByIdResponse> GetSarfaslByIdAsync(long id);
        Task<GetSarfaslByTitleResponse> GetSarfaslByTitleAsync(string title);
        Task<List<GetSarfaslsBySubPeriodIdResponse>> GetSarfaslsBySubPeriodIdAsync(long subPeriodId);
        Task<List<GetSarfaslsByOrganIdDropDownResponse>> GetSarfaslsByOrganIdDropDownAsync(GetSarfaslsByOrganIdDropDownQuery request);
        Task<DataResult<List<GetSarfaslsResponse>>> GetSarfaslsAsync(GetSarfaslsQuery request);
        Task<DataResult<List<GetSarfaslsForExcelResponse>>> GetSarfaslsForExcelAsync(GetSarfaslsForExcelQuery request);
        #endregion

        #region OrganSarfasl
        Task<GetOrganSarfaslByIdResponse> GetOrganSarfaslByIdAsync(long id);
        Task<DataResult<List<GetOrganSarfaslsResponse>>> GetOrganSarfaslsAsync(GetOrganSarfaslsQuery request);

        #endregion
    }
}
