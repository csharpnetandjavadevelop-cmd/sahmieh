using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Users.Entities;

namespace Sahmie.Core.ApplicationServices.Users.DomainServices.GetUserGraph
{
    public class GetUserGraphService : IGetUserGraph
    {
        private readonly IUserCommandRepository _commandRepository;

        public GetUserGraphService(IUserCommandRepository commandRepository)
        {
            _commandRepository = commandRepository;
        }
        public async Task<DomainBusinessResult<User?>> GetGraph(GetUserGraphInputModel model)
        {
            // TODO: Manage User access...
            DomainBusinessResult<User?> result = new();
            var user = await _commandRepository.GetGraph(model);
            if (user is null)
            {
                result.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EXIST, nameof(user));
                return result;
            }

            result.Result = user;
            return result;
        }
    }
}
