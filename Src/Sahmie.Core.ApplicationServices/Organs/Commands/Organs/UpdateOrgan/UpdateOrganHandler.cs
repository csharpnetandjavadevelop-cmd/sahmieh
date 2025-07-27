using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Organs.DomainServices.GetTypesOrganGraph;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.UpdateOrgan;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Organs.Commands.Organs.UpdateOrgan
{
    public class UpdateOrganHandler : CommandHandler<UpdateOrganCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateOrganHandler));
        private readonly IGetOrganGraph _getOrganGraph;
        private readonly IGetTypesOrganGraph _getTypesOrganGraph;
        private readonly IOrganCommandRepository _commandRepository;
        private readonly IOrganQueryRepository _organQueryRepository;
        private readonly ITranslator translator;

        public UpdateOrganHandler(MaadServices maadServices, IGetOrganGraph getOrganGraph, IOrganCommandRepository commandRepository, IOrganQueryRepository organQueryRepository, ITranslator translator, IGetTypesOrganGraph getTypesOrganGraph) : base(maadServices)
        {
            _getOrganGraph = getOrganGraph;
            _commandRepository = commandRepository;
            _organQueryRepository = organQueryRepository;
            this.translator = translator;
            _getTypesOrganGraph = getTypesOrganGraph;
        }

        #endregion
        public override async Task<CommandResult> Handle(UpdateOrganCommand request)
        {
            _logger.Information("UpdateOrganCommand :   {@request}  ", request);

            #region Get Organ Graph
            GetOrganGraphInputModel getOrganGraphInputModel = new()
            {
                Id = request.Id
            };

            var serviceResult = await _getOrganGraph.GetGraph(model: getOrganGraphInputModel);
            if (!serviceResult.IsSuccess)
            {
                foreach (var error in serviceResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(ApplicationServiceStatus.ValidationError);
            }

            var organ = serviceResult.Result;
            var organ_ = _organQueryRepository.GetOrganByIdAsync(organ.Id);

            if (organ != null)
            {
                string[] typeOrgans = ["HajoZiarat", "BonyadShahid", "SetadeDaneshjuyi", "SetadeDaneshamouzi"];
                if (typeOrgans.Contains(organ_.Result.TypeOrganEngTitle))
                {
                    AddMessage(TranslatorKeys.VALIDATION_ERROR_OrganWithOrganTypeCannotBeDeletedOrUpdated);
                    return Result(ApplicationServiceStatus.ValidationError);
                }
            }

            //ArgumentNullException.ThrowIfNull(service, translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, nameof(service)]);


            var serviceResultDup = await _organQueryRepository.GetOrganByTitleAsync(request.Title);

            if (serviceResultDup != null)
            {
                if (serviceResultDup.Id != organ.Id)
                {
                    throw new InvalidDataException(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.Title)]);
                }
            }

            #region Get TypesOrgan Graph
            GetTypesOrganGraphInputModel getTypesOrganGraphInputModel = new()
            {
                Id = request.TypeOrganId
            };
            var typeOrganResult = await _getTypesOrganGraph.GetGraph(model: getTypesOrganGraphInputModel);
            if (!typeOrganResult.IsSuccess)
            {
                foreach (var error in typeOrganResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(ApplicationServiceStatus.ValidationError);
            }

            var _typeOrgan = typeOrganResult.Result;
            #endregion

            #endregion

            OrganUpdateParameter updateParameter = new OrganUpdateParameter(request.Title, request.Description, _typeOrgan, request.IsWebService);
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
