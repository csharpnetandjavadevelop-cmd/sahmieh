using Maad.Core.Domain.Data;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.SahmiehCerts.Entities;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.GetSahmiesByNationalCode;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.IsNotRegisteredInKarevan;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.IsRegisteredInKarevan;

namespace Sahmie.Core.Contract.SahmiehCerts.DomainServices.SahmieGrpcServices
{
    public interface ISahmieCommandGrpcService : IQueryRepository 
    {
        Task<DomainBusinessResult> UpdateIsRegisteredInKarevan(IsRegisteredInKarevanCommand command);
        Task<DomainBusinessResult> UpdateIsNotRegisteredInKarevan(IsNotRegisteredInKarevanCommand command);
    }
}