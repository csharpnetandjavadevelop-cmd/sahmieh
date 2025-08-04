using Maad.Core.Domain.Data;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.SahmiehCerts.Entities;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.GetSahmiesByNationalCode;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.RemoveKarevanDetail;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.AddKarevanDetail;

namespace Sahmie.Core.Contract.SahmiehCerts.DomainServices.SahmieGrpcServices
{
    public interface ISahmieCommandGrpcService : IQueryRepository 
    {
        Task<DomainBusinessResult> AddKarevanDetail(AddKarevanDetailCommand command);
        Task<DomainBusinessResult> RemoveKarevanDetail(RemoveKarevanDetailCommand command);
    }
}