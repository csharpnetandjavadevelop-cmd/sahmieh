using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.SahmiehCerts.Commands;
using Sahmie.Core.Contract.SahmiehCerts.DomainServices.GetSahmieGraph;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.SahmiehCerts.Entities;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.DomainServices.GetSahmieGraph
{
    public class GetSahmieGraph : IGetSahmieGraph
    {
        private readonly ISahmieCommandRepository _commandRepository;

        public GetSahmieGraph(ISahmieCommandRepository commandRepository)
        {
            _commandRepository = commandRepository;
        }
        public async Task<DomainBusinessResult<SahmieCertificate?>> GetGraph(GetSahmieGraphInputModel model)
        {
            // TODO: Manage User access...
            DomainBusinessResult<SahmieCertificate?> result = new();
            var organ = await _commandRepository.GetGraph(model);
            if (organ is null)
            {
                result.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EXIST, nameof(organ));
                return result;
            }

            result.Result = organ;
            return result;
        }
    }
}
