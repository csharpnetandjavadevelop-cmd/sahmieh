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
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.UpdateSahmie;
using Serilog;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.Interface;
using SingelWindow.GrpcService.protos.ExternalApi;
using System.Text.RegularExpressions;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Commands.SahmiehCerts.UpdateSahmie
{
    public class UpdateSahmieHandler : CommandHandler<UpdateSahmieCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateSahmieHandler));
        private readonly IServiceExternalRepository _serviceExternalRepository;
        private readonly IPeriodQueryRepository _periodQueryRepository;
        private readonly ISahmieCommandRepository _commandRepository;
        private readonly ISahmieQueryRepository _queryRepository;
        private readonly IGetSahmieGraph _getSahmieGraph;
        private readonly ITranslator translator;

        public UpdateSahmieHandler(MaadServices maadServices, IGetSahmieGraph getSahmieGraph, ISahmieCommandRepository commandRepository, ISahmieQueryRepository queryRepository, ITranslator translator, IPeriodQueryRepository periodQueryRepository, IServiceExternalRepository serviceExternalRepository) : base(maadServices)
        {
            _getSahmieGraph = getSahmieGraph;
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            this.translator = translator;
            _periodQueryRepository = periodQueryRepository;
            _serviceExternalRepository = serviceExternalRepository;
        }

        #endregion
        public override async Task<CommandResult> Handle(UpdateSahmieCommand request)
        {
            _logger.Information("UpdateSahmieCommand :   {@request}  ", request);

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

            if (sahmie == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, nameof(sahmie)]);
                return result;
            }
            #endregion

            //if (sahmie.IsRegisteredInKarevan)
            if (!string.IsNullOrEmpty(sahmie.KarevanDetail))
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_SahmieIsRegisteredInKarevan]);
                return Result(ApplicationServiceStatus.ValidationError);
            }

            #region Check PostalCode in ExternalApi

            GetPostalCodeResponse postalCodeResponse = new();
            try
            {
                _logger.Information("CreateSahmieCommand serviceExternalRepository GetPostalCode postalcode : {@command.PostalCode}  ", request.PostalCode);
                postalCodeResponse = await _serviceExternalRepository.GetPostalCode(new() { PostalCode = request.PostalCode });
                _logger.Information("CreateSahmieCommand serviceExternalRepository GetPostalCode Response : {@postalCodeResponse}  ", postalCodeResponse);
            }
            catch (RpcException rpcEx)
            {
                _logger.Error("CreateSahmieCommand serviceExternalRepository GetPostalCode RpcException : {@rpcEx}  ", rpcEx);
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.PostalCode], rpcEx.Message);
                return result;
            }
            if (string.IsNullOrWhiteSpace(postalCodeResponse.Address))
            {
                _logger.Error("UpdatePostalCodeAsync serviceExternalRepository GetPostalCode Invalid Result : {@postalCodeResponse}  ", postalCodeResponse);
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.PostalCode]);
                return result;
            }

            #endregion

            var sarfasl = await _periodQueryRepository.GetSarfaslByIdAsync(request.SarfaslId);
            var organSarfasl = await _periodQueryRepository.GetOrganSarfaslsAsync(new RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls.GetOrganSarfaslsQuery()
            {
                OrganId = request.OrganId,
                ProvinceId = request.ProvinceId,
            });
            if (organSarfasl.Data.Count() == 0)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND], nameof(organSarfasl));
                return Result(ApplicationServiceStatus.ValidationError);
            }

            SahmieUpdateParameter updateParameter = new SahmieUpdateParameter(request.CityBirthPlaceId, request.CityDispatchId, request.PostalCode, postalCodeResponse.Address, request.KargroupId, request.JobId, request.EducationId, request.MaritalStatus);
            //Validate validate = new Validate();

            sahmie.Update(updateParameter);
            _logger.Information($"UpdateSahmieCommand :  {sahmie}  ");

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
