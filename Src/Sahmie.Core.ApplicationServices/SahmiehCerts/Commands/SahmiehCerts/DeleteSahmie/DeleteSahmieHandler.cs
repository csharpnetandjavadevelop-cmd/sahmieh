using Grpc.Core;
using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Commands;
using Sahmie.Core.Contract.SahmiehCerts.DomainServices.GetSahmieGraph;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.Domain.SahmiehCerts.Parameters;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.UpdateOrgan;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.DeleteSahmie;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.UpdateSahmie;
using Serilog;
using SingleWindow.CompletionInfo.GrpcClientService.umrah.Interface;
using SingleWindow.CompletionInfo.GrpcClientService.umrah.Repositry;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Commands.SahmiehCerts.DeleteSahmie
{
    public class DeleteSahmieHandler : CommandHandler<DeleteSahmieCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(DeleteSahmieHandler));
        private readonly IUmrahCompletionInfoRepository _umrahCompletionInfoRepository;
        private readonly IPeriodQueryRepository _periodQueryRepository;
        private readonly ISahmieCommandRepository _commandRepository;
        private readonly ISahmieQueryRepository _queryRepository;
        private readonly IGetSahmieGraph _getSahmieGraph;
        private readonly ITranslator translator;

        public DeleteSahmieHandler(MaadServices maadServices, IGetSahmieGraph getSahmieGraph, ISahmieCommandRepository commandRepository, ISahmieQueryRepository queryRepository, ITranslator translator, IPeriodQueryRepository periodQueryRepository, IUmrahCompletionInfoRepository umrahCompletionInfoRepository) : base(maadServices)
        {
            _getSahmieGraph = getSahmieGraph;
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            this.translator = translator;
            _periodQueryRepository = periodQueryRepository;
            _umrahCompletionInfoRepository = umrahCompletionInfoRepository;
        }

        #endregion
        public override async Task<CommandResult> Handle(DeleteSahmieCommand request)
        {
            _logger.Information("DeleteSahmieCommand :   {@request}  ", request);

            #region Get Sahmie Graph
            GetSahmieGraphInputModel getServiceGraphInputModel = new()
            {
                Id = request.Id
            };

            var sahmieResult = await _getSahmieGraph.GetGraph(model: getServiceGraphInputModel);
            if (!sahmieResult.IsSuccess)
            {
                foreach (var error in sahmieResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(ApplicationServiceStatus.ValidationError);
            }

            var sahmie = sahmieResult.Result;



            #endregion

            //if (sahmie.IsRegisteredInKarevan)
            if (!string.IsNullOrEmpty(sahmie.KarevanDetail))
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_SahmieIsRegisteredInKarevan]);
                return Result(ApplicationServiceStatus.ValidationError);
            }

            try
            {
                await _umrahCompletionInfoRepository.CancelSahmie(new SingelWindow.CompletionInfo.GrpcClientService.protos.CompletionInfoUmrah.CancelSahmieRequest()
                {
                    InviteNumber = sahmie.InviteNo,
                    NationalCode = sahmie.NationalCode
                });
            }
            catch (RpcException ex)
            {
                AddMessage(ex.Status.Detail);
                return Result(ApplicationServiceStatus.ValidationError);
            }

            sahmie.Delete();
            _logger.Information($"DeleteSahmieCommand :  {sahmie}  ");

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
