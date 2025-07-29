using Maad.Core.ApplicationServices.Queries;
using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmiesByNationalCode;

namespace Sahmie.Core.Contract.SahmiehCerts.Queries
{
    public interface ISahmieQueryRepository : IQueryRepository
    {
        Task<GetSahmieByIdResponse> GetSahmieByIdAsync(long id);
        Task<DataResult<List<GetSahmiesResponse>>> GetSahmiesAsync(GetSahmiesQuery request);
        Task<GetSahmieByNationalCodeResponce> GetSahmiesByNationalCodeAsync(GetSahmieByNationalCodeQuery query);
    }
}
