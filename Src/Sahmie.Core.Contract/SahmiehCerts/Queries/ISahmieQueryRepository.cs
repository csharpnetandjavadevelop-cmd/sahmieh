using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;

namespace Sahmie.Core.Contract.SahmiehCerts.Queries
{
    public interface ISahmieQueryRepository : IQueryRepository
    {
        Task<GetSahmieByIdResponse> GetSahmieByIdAsync(long id);
        Task<List<GetSahmiesResponse>> GetSahmiesAsync();
    }
}
