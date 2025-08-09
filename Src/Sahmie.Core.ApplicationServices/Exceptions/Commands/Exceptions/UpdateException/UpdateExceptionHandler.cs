using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Exceptions.Commands;
using Sahmie.Core.Contract.Exceptions.DomainServices.GetExceptionGraph;
using Sahmie.Core.Contract.Exceptions.Queries;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Organs.DomainServices.GetTypesOrganGraph;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Exceptions.Parameters;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.UpdateException;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.UpdateOrgan;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Exceptions.Commands.Exceptions.UpdateException
{
    public class UpdateExceptionHandler : CommandHandler<UpdateExceptionCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateExceptionHandler));
        private readonly IGetExceptionGraph _getExceptionsGraph;
        private readonly IExceptionCommandRepository _commandRepository;
        private readonly IExceptionQueryRepository _exceptionsQueryRepository;
        private readonly ITranslator translator;

        public UpdateExceptionHandler(MaadServices maadServices, IGetExceptionGraph getExceptionsGraph, IExceptionCommandRepository commandRepository, IExceptionQueryRepository exceptionsQueryRepository, ITranslator translator) : base(maadServices)
        {
            _getExceptionsGraph = getExceptionsGraph;
            _commandRepository = commandRepository;
            _exceptionsQueryRepository = exceptionsQueryRepository;
            this.translator = translator;
        }

        #endregion
        public override async Task<CommandResult> Handle(UpdateExceptionCommand request)
        {
            _logger.Information("UpdateExceptionCommand :   {@request}  ", request);

            #region Get Exception Graph
            GetExceptionGraphInputModel getExceptionGraphInputModel = new()
            {
                Id = request.Id
            };

            var serviceResult = await _getExceptionsGraph.GetGraph(model: getExceptionGraphInputModel);
            if (!serviceResult.IsSuccess)
            {
                foreach (var error in serviceResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(ApplicationServiceStatus.ValidationError);
            }

            var exceptions = serviceResult.Result;

            var exceptionsResultDup = await _exceptionsQueryRepository.GetExceptionByLetterNoAsync(request.LetterNo);

            if (exceptionsResultDup != null)
            {
                if (exceptionsResultDup.Id != exceptions.Id)
                {
                    throw new InvalidDataException(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.LetterNo)]);
                }
            }



            #endregion

            ExceptionUpdateParameter exceptionsParameter = new ExceptionUpdateParameter(request.LetterNo, request.Description);
            //Validate validate = new Validate();

            exceptions.Update(exceptionsParameter);
            _logger.Information($"UpdateOrganCommand :  {exceptions}  ");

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
