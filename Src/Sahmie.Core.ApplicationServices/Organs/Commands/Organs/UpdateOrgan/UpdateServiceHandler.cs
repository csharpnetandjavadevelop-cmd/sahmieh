using CompletionInfo.Core.Domain.Common.Translators;
using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetServiceGraph;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.UpdateOrgan;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Organs.Commands.Organs.UpdateOrgan
{
    public class UpdateServiceHandler : CommandHandler<UpdateOrganCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateServiceHandler));
        private readonly IGetServiceGraph _getServiceGraph;
        private readonly IOrganCommandRepository _commandRepository;
        private readonly IOrganQueryRepository _organQueryRepository;
        private readonly ITranslator translator;

        public UpdateServiceHandler(MaadServices maadServices, IGetServiceGraph getServiceGraph, IOrganCommandRepository commandRepository, IOrganQueryRepository organQueryRepository, ITranslator translator) : base(maadServices)
        {
            _getServiceGraph = getServiceGraph;
            _commandRepository = commandRepository;
            _organQueryRepository = organQueryRepository;
            this.translator = translator;
        }

        #endregion
        public override async Task<CommandResult> Handle(UpdateOrganCommand request)
        {
            _logger.Information("UpdateOrganCommand :   {@request}  ", request);

            #region Get ConfigAction Graph
            GetOrganGraphInputModel getServiceGraphInputModel = new()
            {
                Id = request.Id
            };

            var serviceResult = await _getServiceGraph.GetGraph(model: getServiceGraphInputModel);
            if (!serviceResult.IsSuccess)
            {
                foreach (var error in serviceResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(ApplicationServiceStatus.ValidationError);
            }

            var organ = serviceResult.Result;

            //ArgumentNullException.ThrowIfNull(service, translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, nameof(service)]);


            var serviceResultDup = await _organQueryRepository.GetOrganByTitleAsync(request.Title);

            if (serviceResultDup != null)
            {
                if (serviceResultDup.Id != organ.Id)
                {
                    throw new InvalidDataException(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.Title)]);
                }
            }



            #endregion

            OrganUpdateParameter updateParameter = new OrganUpdateParameter(request.Title, request.Description, request.TypeOrgan, request.IsWebService);
            //Validate validate = new Validate();

            organ.update(updateParameter);
            _logger.Information($"UpdateOrganCommand :  {organ}  ");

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
