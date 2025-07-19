using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Users.Parameters;
using Sahmie.Core.RequestResponse.Users.Commands.UserInRoles.CreateUserInRole;
using Sahmie.Core.RequestResponse.Users.Commands.Users.CreateUser;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Users.Commands.UserInRoles.CreateUserInRole
{
    public class CreateUserInRoleHandler : CommandHandler<CreateUserInRoleCommand, long>
    {
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateUserInRoleHandler));
        private readonly IUserCommandRepository _commandRepository;
        private readonly IUserQueryRepository _queryRepository;
        private readonly IGetUserGraph _getUserGraph;
        private readonly ITranslator translator;

        public CreateUserInRoleHandler(MaadServices maadServices, IUserCommandRepository commandRepository, IUserQueryRepository queryRepository, ITranslator translator, IGetUserGraph getUserGraph) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            this.translator = translator;
            _getUserGraph = getUserGraph;
        }

        public override async Task<CommandResult<long>> Handle(CreateUserInRoleCommand request)
        {
            _logger.Information("CreateUserInRoleCommand : {@request} ", request);

            #region Prevent Inserting Duplicate User 

            GetUserGraphInputModel getUserGraphInputModel = new()
            {
                Id = request.UserId
            };

            var userResult = await _getUserGraph.GetGraph(model: getUserGraphInputModel);
            if (!userResult.IsSuccess)
            {
                foreach (var error in userResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(-1, ApplicationServiceStatus.ValidationError);
            }

            var user = userResult.Result;

            if (user != null)
            {
                user.updateUserInRoles(request.RoleId);
            }

            #endregion
  
            #region Commit
            await _commandRepository.CommitAsync();
            #endregion

            return Ok(user.Id);
        }
    }
}
