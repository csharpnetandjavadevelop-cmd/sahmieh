using Maad.Core.Domain.Data;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.GetSahmiesByNationalCode;

namespace Sahmie.Core.Contract.SahmiehCerts.DomainServices.SahmieGrpcServices
{
    public interface ISahmieQueryGrpcService:IQueryRepository
    {
        Task<GetSahmieByNationalCodeResponce> GetSahmiesByNationalCode(GetSahmieByNationalCodeQuery getSahmiesQuery);
    }
}