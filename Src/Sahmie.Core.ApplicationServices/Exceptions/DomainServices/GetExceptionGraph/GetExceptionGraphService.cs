using Sahmie.Core.Contract.Exceptions.Commands;
using Sahmie.Core.Contract.Exceptions.DomainServices.GetExceptionGraph;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.ApplicationServices.Exceptions.DomainServices.GetExceptionGraph
{
    public class GetExceptionGraphService : IGetExceptionGraph
    {
        private readonly IExceptionCommandRepository _commandRepository;

        public GetExceptionGraphService(IExceptionCommandRepository commandRepository)
        {
            _commandRepository = commandRepository;
        }
        public async Task<DomainBusinessResult<Domain.Exceptions.Entities.Exception?>> GetGraph(GetExceptionGraphInputModel model)
        {
            // TODO: Manage User access...
            DomainBusinessResult<Domain.Exceptions.Entities.Exception?> result = new();
            var exception = await _commandRepository.GetGraph(model);
            if (exception is null)
            {
                result.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EXIST, nameof(exception));
                return result;
            }

            result.Result = exception;
            return result;
        }
    }
}
