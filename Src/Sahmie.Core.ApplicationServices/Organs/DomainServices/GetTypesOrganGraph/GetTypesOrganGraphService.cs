using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Organs.DomainServices.GetTypesOrganGraph; 
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.ApplicationServices.Organs.DomainServices.GetTypesOrganGraph
{
    public class GetTypesOrganGraphService : IGetTypesOrganGraph
    {
        private readonly IOrganCommandRepository _commandRepository;

        public GetTypesOrganGraphService(IOrganCommandRepository commandRepository)
        {
            _commandRepository = commandRepository;
        }
        public async Task<DomainBusinessResult<TypesOrgan?>> GetGraph(GetTypesOrganGraphInputModel model)
        {
            // TODO: Manage User access...
            DomainBusinessResult<TypesOrgan?> result = new();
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
