using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Users.Commands;
using Sahmie.Core.Contract.Users.DomainServices.GetUserGraph;
using Sahmie.Core.Contract.Users.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Users.Parameters;
using Sahmie.Core.RequestResponse.Users.Commands.Users.CreateUser;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Users.Commands.Users.CreateUser
{
    public class CreateUserHandler : CommandHandler<CreateUserCommand, long>
    {
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateUserHandler));
        private readonly IUserCommandRepository _commandRepository;
        private readonly IUserQueryRepository _queryRepository;
        private readonly IGetUserGraph _getUserGraph;
        private readonly ITranslator translator;

        public CreateUserHandler(MaadServices maadServices, IUserCommandRepository commandRepository, IUserQueryRepository queryRepository, ITranslator translator, IGetUserGraph getUserGraph) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            this.translator = translator;
            _getUserGraph = getUserGraph;
        }

        public override async Task<CommandResult<long>> Handle(CreateUserCommand request)
        {
            _logger.Information("CreateUserCommand : {@request} ", request);

            try
            {
                Mobile mobile = Mobile.FromString(request.MobileNo);
            }
            catch (Exception)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.MobileNo]);
                return Result(-1, ApplicationServiceStatus.ValidationError);
            }

            #region Prevent Inserting Duplicate User 

            GetUserGraphInputModel getUserGraphInputModel = new()
            {
                MobileNo = request.MobileNo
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
                if (user.MobileNo.Value != request.MobileNo)
                {
                    var userResultDup = await _queryRepository.GetUsersAsync(new RequestResponse.Users.Queries.Users.GetUsers.GetUsersQuery() { Mobile = request.MobileNo });

                    if (userResultDup != null)
                    {
                        if (userResultDup.Data.First().Id != user.Id)
                        {
                            throw new InvalidDataException(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.MobileNo)]);
                        }
                    }

                    user.update(new UserUpdateParameter(request.MobileNo, request.OrganId, request.ProvinceId));
                    return Ok(user.Id);
                }
            }

            #endregion

            #region Check Is Valid For Create;
            UserCreateParameter createParameter = new UserCreateParameter(request.NationalCode, request.FirstName, request.LastName, request.MobileNo, request.ManegmentPanelUserId, request.ProvinceId, 0);

            DomainBusinessResult<User> res = User.Create(createParameter);

            if (!res.IsSuccess)
            {
                AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                return Result(0, ApplicationServiceStatus.ValidationError);
            }
            _commandRepository.Insert(res.Result);
            _logger.Information($"CreateUserCommand : {res.Result} ");
            #endregion

            #region Commit
            await _commandRepository.CommitAsync();
            #endregion

            return Ok(res.Result.Id);
        }
    }
}
