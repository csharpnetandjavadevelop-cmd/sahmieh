using Grpc.Core;
using Maad.Core.ApplicationServices.Common;
using Maad.Core.ApplicationServices.Queries;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Maad.Utilities;
using Maad.Utilities.DateTimes;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.ApplicationServices.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Enums.Bank;
using Sahmie.Core.Domain.Common.Enums.DeathStatus;
using Sahmie.Core.Domain.Common.Enums.Sex;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieBankStatus;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;
using Serilog;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.BankMellat.Interface;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.Interface;
using SingelWindow.GrpcService.protos.ExternalApi;
using SingleWindow.ExternalApiGrpcClientService.ExternalApi.BankMelli.Interface;
using System.Text.RegularExpressions;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Queries.SahmiehCerts.GetSahmieBankStatus;

public class GetSahmieBankStatusHandler : QueryHandler<GetSahmieBankStatusQuery, DomainBusinessResult<GetSahmieBankStatusResponse>>
{
    private static readonly ILogger _logger = Log.ForContext(typeof(GetSahmieBankStatusHandler));
    private readonly IDispatchMelliRepositry _dispatchMelliRepositry;
    private readonly IBankingserviserOmereMellatRepository _paydariMellatRepository;
    private readonly IServiceExternalRepository _serviceExternalRepository;
    private readonly ITranslator _translator;

    public GetSahmieBankStatusHandler(MaadServices maadServices,
                                      IDispatchMelliRepositry dispatchMelliRepositry,
                                      IBankingserviserOmereMellatRepository paydariMellatRepository,
                                      IServiceExternalRepository serviceExternalRepository,
                                      ITranslator translator)
        : base(maadServices)
    {
        _dispatchMelliRepositry = dispatchMelliRepositry;
        _paydariMellatRepository = paydariMellatRepository;
        _serviceExternalRepository = serviceExternalRepository;
        _translator = translator;
    }

    public override async Task<QueryResult<DomainBusinessResult<GetSahmieBankStatusResponse>>> Handle(GetSahmieBankStatusQuery request)
    {
        DomainBusinessResult<GetSahmieBankStatusResponse> res = new();
        try
        {
            var sabtAhvalResponse = await _serviceExternalRepository.GetSabtAhaval(new()
            {
                BirthDate = request.BirthDate.ToPersianDateTimeString("yyyyMMdd"),
                NationalCode = request.NationalCode
            });

            if (sabtAhvalResponse is null)
            {
                res.AddError(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_EXIST]);
                return Result(res);
            }


            _logger.Information("serviceExternalRepository GetSabtAhaval response : {@sabtAhvalResponse} ", sabtAhvalResponse);
            Sex genderSex = sabtAhvalResponse.Gender == "مرد" ? Sex.Man : Sex.Woman;
            DeathStatus deathStatusSabteAhval = sabtAhvalResponse.DeathStatus == "0" ? DeathStatus.Alive : DeathStatus.Death;

            GetSahmieBankStatusResponse bankData = new();


            if (request.Bank == Bank.Melli)
            {
                var responseInquiryMelli = await _dispatchMelliRepositry.Inquiry(new()
                {
                    MeliCode = request.NationalCode,
                    ZaerNumber = request.SanadNumber
                });

                _logger.Debug("GetSanad dispatchMelliRepositry Inquiry :  {@responseInquiryMelli}  ", responseInquiryMelli);
                if (responseInquiryMelli.SanadMellies.Any(a => a.ZaerStatusCode == 70) || responseInquiryMelli.SanadMellies.Count() == 0)
                {
                    res.AddError(_translator.GetString(TranslatorKeys.VALIDATION_ERROR_NOT_EXIST));
                    return Result(res);
                }

                if (responseInquiryMelli.SanadMellies.Count() > 0)
                {
                    bankData.FirstName = sabtAhvalResponse.Name;
                    bankData.LastName = sabtAhvalResponse.Family;
                    bankData.FatherName = sabtAhvalResponse.FatherName;
                    bankData.sex = genderSex;
                    bankData.sexId = (byte)genderSex;
                    bankData.DeathStatus = deathStatusSabteAhval.ToString();
                    bankData.NationalCode = request.NationalCode;
                    bankData.IdNo = sabtAhvalResponse.ShenasnameNo;
                    bankData.BirthDate = request.BirthDate;
                    bankData.BirthDateShamsi = sabtAhvalResponse.BirthDate;
                    bankData.SanadNumber = responseInquiryMelli.SanadMellies.First().ZaerNumber;
                    res.Result = bankData;
                }
                return Result(res);
            }

            else if (request.Bank == Bank.Mellat)
            {
                var inquiryMellatRequest = new HajRegInqueryMellatGrpcRequest
                {
                    NationalCode = request.NationalCode,
                    SanadNumber = request.SanadNumber.GetValueOrDefault(),
                };

                _logger.Debug("GetSahmieBankStatus paydariMellatRepository HajRegInqueryMellat request :  {@inquiryMellatRequest}  ", inquiryMellatRequest);

                var inquiryMellatResponse = await _paydariMellatRepository.HajRegInqueryMellat(inquiryMellatRequest);
                if (inquiryMellatResponse.HajRegResult.Any(a => a.SettleDate > 0))
                {
                    res.AddError(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_EXIST]);
                    return Result(res);
                }

                if (inquiryMellatResponse.HajRegResult.Count() > 0)
                {
                    bankData.FirstName = sabtAhvalResponse.Name;
                    bankData.LastName = sabtAhvalResponse.Family;
                    bankData.FatherName = sabtAhvalResponse.FatherName;
                    bankData.sex = genderSex;
                    bankData.sexId = (byte)genderSex;
                    bankData.DeathStatus = deathStatusSabteAhval.ToString();
                    bankData.NationalCode = request.NationalCode;
                    bankData.IdNo = sabtAhvalResponse.ShenasnameNo;
                    bankData.BirthDate = request.BirthDate;
                    bankData.BirthDateShamsi = sabtAhvalResponse.BirthDate;
                    bankData.SanadNumber = inquiryMellatResponse.HajRegResult.First().HajRegNo;
                    res.Result = bankData;
                }
                return Result(res);
            }

            return Result(res);
        }
        catch (RpcException RpcEx)
        {
            res.AddError( RpcEx.Status.Detail);
            return Result(res);
        }
        catch (Exception ex)
        {
            res.AddError(ex.Message);
            return Result(res);
        }
    }
}
