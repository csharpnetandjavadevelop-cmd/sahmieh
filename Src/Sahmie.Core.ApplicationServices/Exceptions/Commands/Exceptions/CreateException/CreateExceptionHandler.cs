using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.DateTimes;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Exceptions.Commands;
using Sahmie.Core.Contract.Exceptions.DomainServices.GetExceptionGraph;
using Sahmie.Core.Contract.Organs.Commands;
using Sahmie.Core.Contract.Organs.DomainServices.GetOrganGraph;
using Sahmie.Core.Contract.Organs.DomainServices.GetTypesOrganGraph;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Enums.Sex;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Exceptions.Parameters;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Organs.Parameters;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.RequestResponse.Exceptions.Commands.Exceptions.CreateException;
using Sahmie.Core.RequestResponse.Organs.Commands.Organs.CreateOrgan;
using Serilog;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.Interface;

namespace Sahmie.Core.ApplicationServices.Exceptions.Commands.Exceptions.CreateException
{
    public class CreateExceptionHandler : CommandHandler<CreateExceptionCommand, long>
    {
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateExceptionHandler));
        private readonly IServiceExternalRepository _serviceExternalRepository;
        private readonly IExceptionCommandRepository _exceptionCommandRepository;
        private readonly IGetExceptionGraph _getExceptionGraph;
        private readonly ITranslator translator;

        public CreateExceptionHandler(MaadServices maadServices, ITranslator translator, IGetExceptionGraph getExceptionGraph, IServiceExternalRepository serviceExternalRepository, IExceptionCommandRepository exceptionCommandRepository) : base(maadServices)
        {
            this.translator = translator;
            _getExceptionGraph = getExceptionGraph;
            _serviceExternalRepository = serviceExternalRepository;
            _exceptionCommandRepository = exceptionCommandRepository;
        }

        public override async Task<CommandResult<long>> Handle(CreateExceptionCommand request)
        {
            _logger.Information("CreateExceptionCommand : {@request} ", request);

            #region Prevent Inserting Duplicate Exception

            #region Get Exceptions Graph
            GetExceptionGraphInputModel getExceptionGraphInputModel = new()
            {
                NationalCode = request.NationalCode
            };

            var exceptionResult = await _getExceptionGraph.GetGraph(model: getExceptionGraphInputModel);
            if (exceptionResult.IsSuccess)
            {
                foreach (var error in exceptionResult.Errors)
                {
                    AddMessage(error.Message, error.Parameters);
                }

                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_IS_DUPLICATED, TranslatorKeys.NationalCode]);
                return Result(-1, ApplicationServiceStatus.ValidationError);
            }

            var _typeOrgan = exceptionResult.Result;
            #endregion

            #endregion

            var sabtAhvalResponse = await _serviceExternalRepository.GetSabtAhaval(new()
            {
                BirthDate = request.BirthDate.ToPersianDateTimeString("yyyyMMdd"),
                NationalCode = request.NationalCode
            });

            if (sabtAhvalResponse is null)
            {
                AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_NOT_EXIST]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            Sex genderSex = sabtAhvalResponse.Gender == "مرد" ? Sex.Man : Sex.Woman;

            #region Check Is Valid For Create;
            ExceptionCreateParameter createParameter = new ExceptionCreateParameter(request.NationalCode, request.BirthDate, sabtAhvalResponse.Name, sabtAhvalResponse.Family, sabtAhvalResponse.FatherName, genderSex, request.LetterNo, request.Description, (int)request.Type, request.Year);

            DomainBusinessResult<Domain.Exceptions.Entities.Exception> res = Domain.Exceptions.Entities.Exception.Create(createParameter);

            if (!res.IsSuccess)
            {
                AddMessage(translator[res.FirstError.Message], nameof(res.FirstError));
                return Result(0, ApplicationServiceStatus.ValidationError);
            }
            _exceptionCommandRepository.Insert(res.Result);
            _logger.Information($"CreateExceptionCommand : {res.Result} ");
            #endregion

            #region Commit
            await _exceptionCommandRepository.CommitAsync();
            #endregion

            return Ok(res.Result.Id);
        }
    }
}
