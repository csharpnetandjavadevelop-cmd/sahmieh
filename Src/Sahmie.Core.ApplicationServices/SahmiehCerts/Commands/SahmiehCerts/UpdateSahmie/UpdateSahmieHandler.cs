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

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Commands.SahmiehCerts.UpdateSahmie
{
    public class UpdateSahmieHandler : CommandHandler<UpdateSahmieCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdateSahmieHandler));
        private readonly IPeriodQueryRepository _periodQueryRepository;
        private readonly ISahmieCommandRepository _commandRepository;
        private readonly ISahmieQueryRepository _queryRepository;
        private readonly IGetSahmieGraph _getSahmieGraph;
        private readonly ITranslator translator;

        public UpdateSahmieHandler(MaadServices maadServices, IGetSahmieGraph getSahmieGraph, ISahmieCommandRepository commandRepository, ISahmieQueryRepository queryRepository, ITranslator translator, IPeriodQueryRepository periodQueryRepository) : base(maadServices)
        {
            _getSahmieGraph = getSahmieGraph;
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            this.translator = translator;
            _periodQueryRepository = periodQueryRepository;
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

            //ArgumentNullException.ThrowIfNull(service, translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, nameof(service)]);


            //var serviceResultDup = await _queryRepository.GetSahmieByTitleAsync(request.Title);

            //if (serviceResultDup != null)
            //{
            //    if (serviceResultDup.Id != organ.Id)
            //    {
            //        throw new InvalidDataException(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.Title)]);
            //    }
            //}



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

            SahmieUpdateParameter updateParameter = new SahmieUpdateParameter(request.Id, sarfasl.PeriodId, sarfasl.SubPeriodId, request.SarfaslId, organSarfasl.Data.First().Id, request.NationalCode, request.FirstName
                , request.LastName, request.FatherName, request.SanadNumber, request.Mobile, request.BirthDate, request.CityBirthPlaceId, request.CityDispatchId, request.PostalCode, request.Iban, request.Address, request.KargroupId, request.IsRegisteredInKarevan);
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
