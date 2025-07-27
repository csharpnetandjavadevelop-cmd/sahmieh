using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.Domain.Users.Parameters;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.UpdateOrgan;
using Sahmie.Core.RequestResponse.Users.Commands.Users.UpdateUser;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Users.Commands.Users.UpdateUser
{
    public class UpdateUserHandler : CommandHandler<UpdateUserCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateUserHandler));
        private readonly IGetUserGraph _getUserGraph;
        private readonly IUserCommandRepository _commandRepository;
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly ITranslator translator;

        public UpdateUserHandler(MaadServices maadServices, IGetUserGraph getUserGraph, IUserCommandRepository commandRepository, IUserQueryRepository userQueryRepository, ITranslator translator) : base(maadServices)
        {
            _getUserGraph = getUserGraph;
            _commandRepository = commandRepository;
            _userQueryRepository = userQueryRepository;
            this.translator = translator;
        }

        #endregion
        public override async Task<CommandResult> Handle(UpdateUserCommand request)
        {
            _logger.Information("UpdateUserCommand :   {@request}  ", request);

            try
            {
                Mobile mobile = Mobile.FromString(request.MobileNo);
            }
            catch (Exception)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.MobileNo]);
                return Result(ApplicationServiceStatus.ValidationError);
            }

            #region Get User Graph
            GetUserGraphInputModel getUserGraphInputModel = new()
            {
                Id = request.Id
            };

            var userResult = await _getUserGraph.GetGraph(model: getUserGraphInputModel);
            if (!userResult.IsSuccess)
            {
                foreach (var error in userResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(ApplicationServiceStatus.ValidationError);
            }

            var user = userResult.Result;

            //ArgumentNullException.ThrowIfNull(service, translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, nameof(service)]);



            var userResultDup = await _userQueryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { Mobile = request.MobileNo });

            if (userResultDup != null)
            {
                if (userResultDup.Data.First().Id != user.Id)
                {
                    throw new InvalidDataException(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.MobileNo)]);
                }
            }

            

            #endregion

            UserUpdateParameter updateParameter = new UserUpdateParameter(request.MobileNo, request.OrganId, request.ProvinceId);
            //Validate validate = new Validate();

            user.update(updateParameter);
            _logger.Information($"UpdateOrganCommand :  {user}  ");

            #region Commit

            await _commandRepository.CommitAsync();

            #endregion

            #region Update Cache

            //await _serviceQueryRepository.UpdateServicesCacheAsync();

            #endregion

            return Ok();
        }
    }
}
