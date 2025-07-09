using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.ApplicationServices.Organs.DomainServices.GetOrganGraph
{
    public class GetOrganGraphService : IGetOrganGraph
    {
        private readonly IOrganCommandRepository _commandRepository;

        public GetOrganGraphService(IOrganCommandRepository commandRepository)
        {
            _commandRepository = commandRepository;
        }
        public async Task<DomainBusinessResult<Organ?>> GetGraph(GetOrganGraphInputModel model)
        {
            // TODO: Manage User access...
            DomainBusinessResult<Organ?> result = new();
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
