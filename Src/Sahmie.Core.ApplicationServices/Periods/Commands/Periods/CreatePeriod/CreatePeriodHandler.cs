using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.CreateOrgan;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.CreatePeriod;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Periods.CreatePeriod
{
    public class CreatePeriodHandler : CommandHandler<CreatePeriodCommand, long>
    {
        private static readonly ILogger _logger = Log.ForContext(typeof(CreatePeriodHandler));
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IPeriodQueryRepository _queryRepository;
        private readonly ITranslator translator;

        public CreatePeriodHandler(MaadServices maadServices, IPeriodCommandRepository commandRepository, IPeriodQueryRepository queryRepository, ITranslator translator) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            this.translator = translator;
        }

        public override async Task<CommandResult<long>> Handle(CreatePeriodCommand request)
        {
            _logger.Information("CreatePeriodCommand : {@request} ", request);

            #region Prevent Inserting Duplicate Service

            var organResultDup = await _queryRepository.GetPeriodByTitleAsync(request.Title);

            if (organResultDup != null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.Title)]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            #endregion

            #region Check Is Valid For Create;
            PeriodCreateParameter createParameter = new PeriodCreateParameter(request.FromDate, request.ToDate, request.Title, (PeriodType)request.Type, request.Year);

            DomainBusinessResult<Period> res = Period.Create(createParameter);
            ArgumentNullException.ThrowIfNull(res);
            ArgumentNullException.ThrowIfNull(res.Result);

            if (!res.IsSuccess)
            {
                AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                return Result(0, ApplicationServiceStatus.ValidationError);
            }
            _commandRepository.Insert(res.Result);
            _logger.Information($"CreatePeriodCommand : {res.Result} ");
            #endregion

            #region Commit
            await _commandRepository.CommitAsync();
            #endregion

            return Ok(res.Result.Id);
        }
    }
}
