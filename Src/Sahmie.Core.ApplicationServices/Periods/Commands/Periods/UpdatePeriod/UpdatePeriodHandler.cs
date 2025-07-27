using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.Commands;
using Sahmie.Core.Contract.Periods.DomainServices.GetPeriodGraph;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Periods.Parameters;
using Sahmie.Core.RequestResponse.Periods.Commands.Periods.UpdatePeriod;
using Serilog;

namespace Sahmie.Core.ApplicationServices.Periods.Commands.Periods.UpdatePeriod
{
    public class UpdatePeriodHandler : CommandHandler<UpdatePeriodCommand>
    {
        #region DI & Ctor
        private static readonly ILogger _logger = Log.ForContext(typeof(UpdatePeriodHandler));
        private readonly IGetPeriodGraph _getPeriodGraph;
        private readonly IPeriodCommandRepository _commandRepository;
        private readonly IPeriodQueryRepository _queryRepository;
        private readonly ITranslator translator;

        public UpdatePeriodHandler(MaadServices maadServices, IGetPeriodGraph getPeriodGraph, IPeriodCommandRepository commandRepository, IPeriodQueryRepository queryRepository, ITranslator translator) : base(maadServices)
        {
            _getPeriodGraph = getPeriodGraph;
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            this.translator = translator;
        }

        #endregion
        public override async Task<CommandResult> Handle(UpdatePeriodCommand request)
        {
            _logger.Information("UpdatePeriodCommand :   {@request}  ", request);

            #region Get Period Graph
            GetPeriodGraphInputModel getPeriodGraphInputModel = new()
            {
                Id = request.Id
            };

            var periodResult = await _getPeriodGraph.GetGraph(model: getPeriodGraphInputModel);
            if (!periodResult.IsSuccess)
            {
                foreach (var error in periodResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }
                return Result(ApplicationServiceStatus.ValidationError);
            }

            var period = periodResult.Result;

            if (period == null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Period]);
                return Result(ApplicationServiceStatus.ValidationError);
            }


            var serviceResultDup = await _queryRepository.GetPeriodByTitleAsync(request.Title);

            if (serviceResultDup != null)
            {
                if (serviceResultDup.Id != period.Id)
                {
                    throw new InvalidDataException(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.Title)]);
                }
            }



            #endregion

            PeriodUpdateParameter updateParameter = new PeriodUpdateParameter(request.Id, request.FromDate, request.ToDate, request.Title, request.Type, request.Year);
            //Validate validate = new Validate();

            period.Update(updateParameter);
            _logger.Information($"UpdatePeriodCommand :  {period}  ");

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
