using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Commands;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.Domain.SahmiehCerts.Entities;
using Sahmie.Core.Domain.SahmiehCerts.Parameters;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.CreateOrgan;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using Serilog;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie
{
    public class CreateSahmieHandler : CommandHandler<CreateSahmieCommand, long>
    {
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateSahmieHandler));
        private readonly ISahmieCommandRepository _commandRepository;
        private readonly ISahmieQueryRepository _queryRepository;
        private readonly ITranslator translator;

        public CreateSahmieHandler(MaadServices maadServices, ISahmieCommandRepository commandRepository, ISahmieQueryRepository queryRepository, ITranslator translator) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            this.translator = translator;
        }

        public override async Task<CommandResult<long>> Handle(CreateSahmieCommand request)
        {
            _logger.Information("CreateSahmieCommand : {@request} ", request);

            #region Prevent Inserting Duplicate Service

            //var organResultDup = await _queryRepository.GetSahmieByTitleAsync(request.Title);

            //if (organResultDup != null)
            //{
            //    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.Title)]);
            //    return Result(0, ApplicationServiceStatus.ValidationError);
            //}

            #endregion

            #region Check Is Valid For Create;
            SahmieCreateParameter createParameter = new SahmieCreateParameter(request.PeriodId, request.SubPeriodId, request.SarfaslId, request.OrganSarfalId, request.NationalCode, request.FirstName
                , request.LastName, request.FatherName, request.SanadNumber, request.Mobile, request.BirthDate, request.CityBirthPlaceId, request.CityDispatchId, request.PostalCode, request.Iban, request.Address, request.KargroupId, request.IsRegisteredInKarevan);

            DomainBusinessResult<SahmieCertificate> res = SahmieCertificate.Create(createParameter);

            if (!res.IsSuccess)
            {
                AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                return Result(0, ApplicationServiceStatus.ValidationError);
            }
            _commandRepository.Insert(res.Result);
            _logger.Information($"CreateSahmieCommand : {res.Result} ");
            #endregion

            #region Commit
            await _commandRepository.CommitAsync();
            #endregion

            return Ok(res.Result.Id);
        }
    }
}
