using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmiesByNationalCode;

namespace Sahmie.Core.Contract.SahmiehCerts.DomainServices.SahmieGrpcServices
{
    public interface ISahmieQueryGrpcService:IQueryRepository
    {
        Task<GetSahmieByNationalCodeResponce> GetSahmiesByNationalCode(GetSahmieByNationalCodeQuery getSahmiesQuery);
    }
}