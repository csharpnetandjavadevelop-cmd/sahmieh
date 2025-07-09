using Maad.Core.Domain.Data;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.SahmiehCerts.DomainServices.GetSahmieGraph;
using Sahmie.Core.Domain.SahmiehCerts.Entities;

namespace Sahmie.Core.Contract.SahmiehCerts.Commands
{
    public interface ISahmieCommandRepository : ICommandRepository<SahmieCertificate>
    {
        Task<SahmieCertificate?> GetGraph(GetSahmieGraphInputModel model);
    }
}
