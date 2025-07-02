using CompletionInfo.Core.Domain.Common.DomainBusiness;
using CompletionInfo.Core.Domain.Common.Translators;
using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.CreateOrgan;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Periods.CreatePeriod
{
    public class CreatePeriodHandler : CommandHandler<CreatePeriodCommand, long>
    {
        private static readonly ILogger _logger = Log.ForContext(typeof(CreatePeriodHandler));
        private readonly IOrganCommandRepository _commandRepository;
        private readonly IOrganQueryRepository _queryRepository;
        private readonly ITranslator translator;

        public CreatePeriodHandler(MaadServices maadServices, IOrganCommandRepository commandRepository, IOrganQueryRepository queryRepository, ITranslator translator) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            this.translator = translator;
        }

        public override async Task<CommandResult<long>> Handle(CreateOrganCommand request)
        {
            _logger.Information("CreateOrganCommand : {@request} ", request);

            #region Prevent Inserting Duplicate Service

            var organResultDup = await _queryRepository.GetOrganByTitleAsync(request.Title);

            if (organResultDup != null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.Title)]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            #endregion

            #region Check Is Valid For Create;
            OrganCreateParamter createParameter = new OrganCreateParamter(request.Title, request.Description, request.TypeOrgan, request.IsWebService);

            DomainBusinessResult<Organ> res = Organ.Create(createParameter); 

            if (!res.IsSuccess)
            {
                AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                return Result(0, ApplicationServiceStatus.ValidationError);
            }
            _commandRepository.Insert(res.Result);
            _logger.Information($"CreateOrganCommand : {res.Result} ");
            #endregion

            #region Commit
            await _commandRepository.CommitAsync();
            #endregion

            return Ok(res.Result.Id);
        }
    }
}
