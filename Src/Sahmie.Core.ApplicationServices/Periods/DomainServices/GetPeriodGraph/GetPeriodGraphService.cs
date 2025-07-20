using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Core.ApplicationServices.Periods.DomainServices.GetPeriodGraph
{
    public class GetPeriodGraphService : IGetPeriodGraph
    {
        private readonly IPeriodCommandRepository _commandRepository;

        public GetPeriodGraphService(IPeriodCommandRepository commandRepository)
        {
            _commandRepository = commandRepository;
        }
        public async Task<DomainBusinessResult<Period?>> GetGraph(GetPeriodGraphInputModel model)
        {
            // TODO: Manage User access...
            DomainBusinessResult<Period> result = new();
            var period = await _commandRepository.GetGraph(model);
            if (period is null)
            {
                result.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EXIST, nameof(period));
                return result;
            }

            result.Result = period;
            return result;
        }
    }
}
