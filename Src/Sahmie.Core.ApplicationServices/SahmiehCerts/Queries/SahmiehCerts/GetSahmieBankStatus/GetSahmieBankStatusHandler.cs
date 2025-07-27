using Maad.Core.ApplicationServices.Common;
using Maad.Core.ApplicationServices.Queries;
using Maad.Utilities;
using Sahmie.Core.ApplicationServices.SahmiehCerts.Commands.SahmiehCerts.CreateSahmie;
using Sahmie.Core.Contract.Organs.Queries;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Domain.Common.Enums.Bank;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.Organs.Queries.Organs.GetOrganById;
using Sahmie.Core.RequestResponse.Periods.Queries.OrganSarfasl.GetOrganSarfaslById;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieBankStatus;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieById;
using Serilog;
using SingelWindow.ExternalApiGrpcClientService.ExternalApi.BankMellat.Interface;
using SingelWindow.GrpcService.protos.ExternalApi;
using SingleWindow.ExternalApiGrpcClientService.ExternalApi.BankMelli.Interface;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.Queries.SahmiehCerts.GetSahmieBankStatus;

public class GetSahmieBankStatusHandler : QueryHandler<GetSahmieBankStatusQuery, GetSahmieBankStatusResponse>
{
    private static readonly ILogger _logger = Log.ForContext(typeof(GetSahmieBankStatusHandler));
    private readonly IDispatchMelliRepositry _dispatchMelliRepositry;
    private readonly IBankingserviserOmereMellatRepository _paydariMellatRepository;

    public GetSahmieBankStatusHandler(MaadServices maadServices, IDispatchMelliRepositry dispatchMelliRepositry, IBankingserviserOmereMellatRepository paydariMellatRepository)
        : base(maadServices)
    {
        _dispatchMelliRepositry = dispatchMelliRepositry;
        _paydariMellatRepository = paydariMellatRepository;
    }

    public override async Task<QueryResult<GetSahmieBankStatusResponse>> Handle(GetSahmieBankStatusQuery request)
    {
        GetSahmieBankStatusResponse res = new GetSahmieBankStatusResponse();
        if ((Bank)request.Bank == Bank.Melli)
        {
            var responseInquiryMelli = await _dispatchMelliRepositry.Inquiry(new()
            {
                MeliCode = request.NationalCode,
                ZaerNumber = request.SanadNumber
            });

            _logger.Debug("GetSanad dispatchMelliRepositry Inquiry :  {@responseInquiryMelli}  ", responseInquiryMelli);

            res.Melli = new MelliObject();

            res.Melli.FirstName = responseInquiryMelli.SanadMellies.First().FirstName;
            res.Melli.LastName = responseInquiryMelli.SanadMellies.First().LastName;
            res.Melli.FatherName = responseInquiryMelli.SanadMellies.First().FatherName;
            res.Melli.BranchCode = responseInquiryMelli.SanadMellies.First().BranchCode;
            res.Melli.ZaerNumber = responseInquiryMelli.SanadMellies.First().ZaerNumber;
            res.Melli.BirthDate = responseInquiryMelli.SanadMellies.First().BirthDate;
            res.Melli.FirstAmount = responseInquiryMelli.SanadMellies.First().FirstAmount;
            res.Melli.NationalCode = responseInquiryMelli.SanadMellies.First().MeliCode;
            res.Melli.Priority = responseInquiryMelli.SanadMellies.First().Priority;
            res.Melli.RegisterDate = responseInquiryMelli.SanadMellies.First().RegisterDate;
            res.Melli.ZaerStatus = responseInquiryMelli.SanadMellies.First().ZaerStatus;
            res.Melli.ZaerStatusCode = responseInquiryMelli.SanadMellies.First().ZaerStatusCode;

            return Result(res);
        }

        else if ((Bank)request.Bank == Bank.Mellat)
        {
            var inquiryMellatRequest = new HajRegInqueryMellatGrpcRequest
            {
                NationalCode = request.NationalCode,
                SanadNumber = request.SanadNumber.GetValueOrDefault(),
            };

            _logger.Debug("GetSahmieBankStatus paydariMellatRepository HajRegInqueryMellat request :  {@inquiryMellatRequest}  ", inquiryMellatRequest);

            var inquiryMellatResponse = await _paydariMellatRepository.HajRegInqueryMellat(inquiryMellatRequest);

            res.Mellat = new MellatObject();

            res.Mellat.BirthDate = inquiryMellatResponse.HajRegResult.First().BirthDate;
            res.Mellat.CreateDate = inquiryMellatResponse.HajRegResult.First().CreateDate;
            res.Mellat.Name = inquiryMellatResponse.HajRegResult.First().Name;
            res.Mellat.Family = inquiryMellatResponse.HajRegResult.First().Family;
            res.Mellat.FatherName = inquiryMellatResponse.HajRegResult.First().FatherName;
            res.Mellat.SendDate = inquiryMellatResponse.HajRegResult.First().SendDate;
            res.Mellat.GroupNo = inquiryMellatResponse.HajRegResult.First().GroupNo;
            res.Mellat.HajRegNo = inquiryMellatResponse.HajRegResult.First().HajRegNo;
            res.Mellat.HajType = inquiryMellatResponse.HajRegResult.First().HajType;
            res.Mellat.IdNo = inquiryMellatResponse.HajRegResult.First().IdNo;
            res.Mellat.NationalCode = inquiryMellatResponse.HajRegResult.First().NationalCode;
            res.Mellat.Priority = inquiryMellatResponse.HajRegResult.First().Priority;
            res.Mellat.TrustAmnt = inquiryMellatResponse.HajRegResult.First().TrustAmnt;
            res.Mellat.SettleDate = inquiryMellatResponse.HajRegResult.First().SettleDate;
            res.Mellat.Sex = inquiryMellatResponse.HajRegResult.First().Sex;
            res.Mellat.StatusX = inquiryMellatResponse.HajRegResult.First().StatusX;
            res.Mellat.StatusDate = inquiryMellatResponse.HajRegResult.First().StatusDate;
            res.Mellat.SendAmnt = inquiryMellatResponse.HajRegResult.First().SendAmnt;

            return Result(res);
        }




        return Result(null);
    }
}
