using Maad.Core.ApplicationServices.Commands;
using Maad.Core.ApplicationServices.Common;
using Maad.Utilities;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.SahmiehCerts.Commands;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.SahmiehCerts.Entities;
using Sahmie.Core.Domain.SahmiehCerts.Parameters;
using Sahmie.Core.RequestResponse.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using Serilog;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Domain.Periods.Enums;
using SingleWindow.ExternalApiGrpcClientService.ExternalApi.BankMelli.Interface;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.BankMellat.Interface;
using SingelWindow.GrpcService.protos.ExternalApi;
using Grpc.Core;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.Interface;
using SingleWindow.CompletionInfo.GrpcClientService.umrah.Interface;
using SingelWindow.CompletionInfo.GrpcClientService.protos.CompletionInfoUmrah;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfasls;
using System.Text.RegularExpressions;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.RegisterOmreh.Interface;
using Google.Protobuf.WellKnownTypes;
using Sahmie.Core.Contract.SahmiehCerts.DomainServices.GetSahmieGraph;
using Sahmie.Core.Contract.Exceptions.Queries;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie
{
    public class CreateSahmieHandler : CommandHandler<CreateSahmieCommand, long>
    {
        private static readonly ILogger _logger = Log.ForContext(typeof(CreateSahmieHandler));
        private readonly IPeriodQueryRepository _periodQueryRepository;
        private readonly IExceptionQueryRepository _exceptionQueryRepository;
        private readonly ISahmieCommandRepository _commandRepository;
        private readonly ISahmieQueryRepository _queryRepository;
        private readonly IDispatchMelliRepositry _dispatchMelliRepositry;
        private readonly IBankingserviserOmereMellatRepository _paydariMellatRepository;
        private readonly IServiceExternalRepository _serviceExternalRepository;
        private readonly ITranslator _translator;
        private readonly IUmrahCompletionInfoRepository _umrahCompletionInfoRepository;
        private readonly IRegisterOmrehRepository _registerOmrehRepository;
        private readonly IGetSahmieGraph _getSahmieGraph;


        public CreateSahmieHandler(MaadServices maadServices,
                                   ISahmieCommandRepository commandRepository,
                                   ISahmieQueryRepository queryRepository,
                                   ITranslator translator,
                                   IPeriodQueryRepository periodQueryRepository,
                                   IBankingserviserOmereMellatRepository paydariMellatRepository,
                                   IDispatchMelliRepositry dispatchMelliRepositry,
                                   IServiceExternalRepository serviceExternalRepository,
                                   IRegisterOmrehRepository registerOmrehRepository,
                                   IUmrahCompletionInfoRepository umrahCompletionInfoRepository,
                                   IGetSahmieGraph getSahmieGraph,
                                   IExceptionQueryRepository exceptionQueryRepository) : base(maadServices)
        {
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            _translator = translator;
            _periodQueryRepository = periodQueryRepository;
            _paydariMellatRepository = paydariMellatRepository;
            _dispatchMelliRepositry = dispatchMelliRepositry;
            _serviceExternalRepository = serviceExternalRepository;
            _umrahCompletionInfoRepository = umrahCompletionInfoRepository;
            _registerOmrehRepository = registerOmrehRepository;
            _getSahmieGraph = getSahmieGraph;
            _exceptionQueryRepository = exceptionQueryRepository;
        }

        public override async Task<CommandResult<long>> Handle(CreateSahmieCommand request)
        {
            _logger.Information("CreateSahmieCommand : {@request} ", request);

            #region Prevent Inserting Duplicate Service

            var sarfasl = await _periodQueryRepository.GetSarfaslByIdAsync(request.SarfaslId);
            if (sarfasl is null)
            {
                AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND], nameof(sarfasl));
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            //var organResultDup = await _queryRepository.GetSahmieByTitleAsync(request.Title);

            //if (organResultDup != null)
            //{
            //    AddMessage(translator[TranslatorKeys.VALIDATION_ERROR_MUST_BE_UNIQUE, nameof(request.Title)]);
            //    return Result(0, ApplicationServiceStatus.ValidationError);
            //}

            var duplicateNationalCode = await _getSahmieGraph.GetGraph(new GetSahmieGraphInputModel()
            { NationalCode = request.NationalCode, PeriodType = sarfasl.PeriodTypeId, Year = sarfasl.PeriodYear });
            if (duplicateNationalCode.IsSuccess)
            {
                var sahmieDup = await _periodQueryRepository.GetOrganSarfaslByIdAsync(duplicateNationalCode.Result.OrganSarfaslId);

                AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_Sahmie_Is_Duplicate, sahmieDup.ProvinceTitle]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            #endregion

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
                AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.PostalCode], rpcEx.Message);
                return result;
            }
            if (string.IsNullOrWhiteSpace(postalCodeResponse.Address))
            {
                _logger.Error("CreateSahmieCommand serviceExternalRepository GetPostalCode Invalid Result : {@postalCodeResponse}  ", postalCodeResponse);
                AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.PostalCode]);
                return result;
            }

            #endregion

            #region Check Is Valid For Create;

            if (sarfasl.NotDispatchYears > 0)
            {
                try
                {
                    var passengerData = await _registerOmrehRepository.GetSearchAllPassengerAsync(new GetGrpsGetSearchAllPassengerRequest() { NationalCode = request.NationalCode, Year = sarfasl.PeriodYear = sarfasl.NotDispatchYears });
                    if (passengerData != null)
                    {
                        AddMessage(_translator.GetString(TranslatorKeys.VALIDATION_ERROR_PERSON_Has_Dispatched_In_Recent_Years, TranslatorKeys.KargroupId));
                        return Result(0, ApplicationServiceStatus.ValidationError);
                    }
                }
                catch (RpcException ex) when (ex.StatusCode != StatusCode.NotFound)
                {
                    AddMessage(ex.Status.Detail);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }
            }


            var exception = await _exceptionQueryRepository.GetExceptionsAsync(new RequestResponse.Exceptions.Queries.Exceptions.GetExceptions.GetExceptionsQuery()
            {
                PeriodType = (PeriodType)sarfasl.PeriodTypeId,
                Year = sarfasl.PeriodYear,
                NationalCode = request.NationalCode,
            });


            bool isException = exception != null && exception.Data.Count() > 0;

            if (!isException && sarfasl.IsFollowParent == true)
            {
                if (string.IsNullOrEmpty(request.NationalCodeFollower) || string.IsNullOrEmpty(request.SanadNumberFollower.ToString()))
                {
                    AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY_NationalCodeANDSANADNUMBERFollower]);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }

                var completion = await _umrahCompletionInfoRepository.GetUmrahCompletionSanadByNationalCodeAndSanadNo(new()
                {
                    NationalCode = request.NationalCodeFollower,
                    SanadNumber = (long)request.SanadNumberFollower
                });

                if (completion is null)
                {
                    AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_FollowSanadNotFoundInSingleWindow]);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }

                if (completion.UmrahSanaddetail.FollowPersonId is not null || completion.UmrahSanaddetail.IsSahmie)
                {
                    AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_FollowPersonSanadCannotBeSahmie]);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }

                //List<StateSanadUmrah> stateValid = [StateSanadUmrah.Paid, StateSanadUmrah.Reserved];
                //if (stateValid.Any(a => a != completion.UmrahSanaddetail.StateSanad))
                //{
                //    AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_Valid_FollowerStateSanadNumber]);
                //    return Result(0, ApplicationServiceStatus.ValidationError);
                //}

            }
            #region BonyadShahid service
            if (sarfasl.TypeOrganTitle == "BonyadShahid")
            {
                try
                {
                    GetBonyadShahidDetailGrpcRequest GetDetailRequest = new() { NationalCode = request.NationalCode };

                    var result = await _serviceExternalRepository.GetBonyadShahidDetailGrpc(GetDetailRequest);
                    if (result.ApplicantId == "0")
                    {
                        AddMessage(_translator.GetString(TranslatorKeys.VALIDATION_ERROR_INVALID_ServiceData, TranslatorKeys.BonyadShahid));
                        return Result(0, ApplicationServiceStatus.ValidationError);
                    }
                }
                catch (RpcException RpcEx)
                {
                    AddMessage(RpcEx.Status.Detail);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }
                catch (Exception Ex)
                {
                    AddMessage(Ex.Message);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }
            }
            if (!isException && sarfasl.IsKarevanMandetory)
            {
                if (request.KargroupId < 1000)
                {
                    AddMessage(_translator.GetString(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.KargroupId));
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }

                if ((PeriodType)sarfasl.PeriodTypeId == PeriodType.Umrah)
                {
                    var karevanData = await _registerOmrehRepository.GetKarevanOmreh(new GetGrpcKarevanOmrehRequest() { KargroupId = (long)request.KargroupId });
                    if (karevanData == null)
                    {
                        AddMessage(_translator.GetString(TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.KargroupId));
                        return Result(0, ApplicationServiceStatus.ValidationError);
                    }
                }
            }
            #endregion

            var organSarfasl = await _periodQueryRepository.GetOrganSarfaslsAsync(new GetOrganSarfaslsQuery()
            {
                OrganId = request.OrganId,
                ProvinceId = request.ProvinceId,
            });

            if (organSarfasl.Data.Count() == 0)
            {
                AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND], nameof(organSarfasl));
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            var PrvOrgansarfasl = organSarfasl.Data.SingleOrDefault(s => s.OrganId == request.OrganId && s.ProvinceId == request.ProvinceId && s.SarfaslId == sarfasl.Id);

            if (PrvOrgansarfasl is null)
            {
                AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND], nameof(organSarfasl));
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            if (PrvOrgansarfasl.SumSahmiehRegistered + 1 > PrvOrgansarfasl.SahmiehCount)
            {
                AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_SahmieCountIsOver]);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }
            if (sarfasl.TypeRegistry == TypeRegister.WithoutSanad)
            {

                var inquiryMellatRequest = new HajRegInqueryMellatGrpcRequest
                {
                    NationalCode = request.NationalCode,
                };

                _logger.Debug("GetSanad paydariMellatRepository HajRegInqueryMellat request :  {@inquiryMellatRequest}  ", inquiryMellatRequest);

                var inquiryMellatResponse = await _paydariMellatRepository.HajRegInqueryMellat(inquiryMellatRequest);
                foreach (var item in inquiryMellatResponse.HajRegResult)
                {
                    if (item.SettleDate != 0)
                    {
                        AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_ZaerHasSanad]);
                        return Result(0, ApplicationServiceStatus.ValidationError);
                    }
                }

                var responseInquiryMelli = await _dispatchMelliRepositry.Inquiry(new()
                {
                    MeliCode = request.NationalCode,
                });

                _logger.Debug("GetSanad dispatchMelliRepositry Inquiry :  {@responseInquiryMelli}  ", responseInquiryMelli);

                foreach (var item in responseInquiryMelli.SanadMellies)
                {
                    if (item.ZaerStatus == "70")
                    {
                        AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_ZaerHasSanad]);
                        return Result(0, ApplicationServiceStatus.ValidationError);
                    }
                }
            }
            //else
            //{
            //    if (request.SanadNumber > 0)
            //    {

            //    }
            //}




            SahmieCreateParameter createParameter = new SahmieCreateParameter(sarfasl.PeriodId,
                                                                              sarfasl.SubPeriodId,
                                                                              request.SarfaslId,
                                                                              organSarfasl.Data.First().Id,
                                                                              request.NationalCode,
                                                                              request.FirstName,
                                                                              request.LastName,
                                                                              request.FatherName,
                                                                              request.SanadNumber,
                                                                              request.MobileNumber,
                                                                              request.BirthDate,
                                                                              request.CityBirthPlaceId,
                                                                              request.CityDispatchId,
                                                                              request.PostalCode,
                                                                              postalCodeResponse.Address,
                                                                              request.KargroupId,
                                                                              request.SanadNumberFollower,
                                                                              request.NationalCodeFollower,
                                                                              request.Sex,
                                                                              request.JobId,
                                                                              request.EducationId,
                                                                              request.MaritalStatus,
                                                                              request.Religion);

            DomainBusinessResult<SahmieCertificate> res = SahmieCertificate.Create(createParameter);

            if (!res.IsSuccess)
            {
                AddMessage(_translator[res.FirstError.Message], nameof(res.FirstError));
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            var sahmie_ = res.Result;

            var subperiod = await _periodQueryRepository.GetSubPeriodByIdAsync(sarfasl.SubPeriodId);
            if (subperiod == null)
            {
                AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND], TranslatorKeys.SubPeriod);
                return Result(0, ApplicationServiceStatus.ValidationError);
            }

            try
            {
                var reqeust = new CreateSahmieRequest()
                {
                    InviteNumber = sahmie_.InviteNo,
                    CityDispatchId = sahmie_.CityDispatchId,
                    //FollowingNationalCode = sarfasl.IsFollowParent ? sahmie_.NationalCodeFollower : null,
                    //FollowingSanadNumber = sarfasl.IsFollowParent ? sahmie_.SanadNumberFollower : null,
                    KargroupId = sahmie_.KargroupId.HasValue ? sahmie_.KargroupId : 0,
                    SahmieType = SingleWindow.CompletionInfo.GrpcClientService.Protos.sahmieh.SahmieType.Normal,
                    FromDate = Timestamp.FromDateTime(DateTime.SpecifyKind(subperiod.FromDate, DateTimeKind.Utc)),
                    ToDate = Timestamp.FromDateTime(DateTime.SpecifyKind(subperiod.ToDate, DateTimeKind.Utc)),
                    Sahmie = new CreateSahmieGrpcModel()
                    {
                        Address = sahmie_.Address,
                        BirthDate = Timestamp.FromDateTime(DateTime.SpecifyKind(sahmie_.BirthDate, DateTimeKind.Utc)),
                        CityBirthPlaceId = sahmie_.CityBirthPlaceId,
                        CityId = sahmie_.CityDispatchId,
                        DeathStatus = DeathStatus.Alive,
                        EducationId = sahmie_.EducationId,
                        FatherName = sahmie_.FatherName,
                        FirstName = sahmie_.FullName.FirstName,
                        Lastname = sahmie_.FullName.LastName,
                        IdNumber = request.IdNumber,
                        JobId = sahmie_.JobId,
                        MariageStatus = (MariagesStatus)sahmie_.MaritalStatus,
                        MobileNo = sahmie_.Mobile.Value,
                        NationalCode = sahmie_.NationalCode,
                        PostalCode = sahmie_.PostalCode.Value,
                        Religion = sahmie_.Religion,
                        SanadNumber = sahmie_.SanadNumber.HasValue ? sahmie_.SanadNumber.Value : null,
                        Sex = (Sex)sahmie_.Sex
                    }
                };

                if (sarfasl.IsFollowParent)
                {
                    reqeust.FollowingNationalCode = sahmie_.NationalCodeFollower;
                    reqeust.FollowingSanadNumber = sahmie_.SanadNumberFollower;
                }

                var createSahmieResult = await _umrahCompletionInfoRepository.CreateSahmie(reqeust);

                if (!createSahmieResult.Result)
                {
                    AddMessage(_translator[TranslatorKeys.VALIDATION_ERROR_Sahmie_NOT_Created_In_CompletionInfo]);
                    return Result(0, ApplicationServiceStatus.ValidationError);
                }

            }
            catch (RpcException ex)
            {
                AddMessage(_translator.GetString(ex.Status.Detail));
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
