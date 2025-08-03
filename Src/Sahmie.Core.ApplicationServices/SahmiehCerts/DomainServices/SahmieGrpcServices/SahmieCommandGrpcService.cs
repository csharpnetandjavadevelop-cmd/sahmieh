using Azure.Core;
using Maad.Utilities.Services.Localizations;
using Sahmie.Core.Contract.Periods.Queries;
using Sahmie.Core.Contract.SahmiehCerts.Commands;
using Sahmie.Core.Contract.SahmiehCerts.DomainServices.GetSahmieGraph;
using Sahmie.Core.Contract.SahmiehCerts.DomainServices.SahmieGrpcServices;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.GetSahmiesByNationalCode;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.IsNotRegisteredInKarevan;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.IsRegisteredInKarevan;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;
using SingelWindow.GrpcService.protos.ExternalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.DomainServices.SahmieGrpcServices
{
    public class SahmieCommandGrpcService : ISahmieCommandGrpcService
    {
        private readonly ISahmieCommandRepository _sahmieCommandRepository;
        private readonly IPeriodQueryRepository _periodQueryRepository;
        private readonly ITranslator _translator;

        public SahmieCommandGrpcService(ISahmieCommandRepository sahmieCommandRepository, ITranslator translator, IPeriodQueryRepository periodQueryRepository)
        {
            _sahmieCommandRepository = sahmieCommandRepository;
            _translator = translator;
            _periodQueryRepository = periodQueryRepository;
        }

        public async Task<DomainBusinessResult> UpdateIsRegisteredInKarevan(IsRegisteredInKarevanCommand command)
        {
            DomainBusinessResult res = new DomainBusinessResult();
            GetSahmieGraphInputModel getServiceGraphInputModel = new()
            {
                NationalCode = command.NationalCode,
                InviteNo = command.InviteNo
            };

            var sahmieGraph = await _sahmieCommandRepository.GetGraph(getServiceGraphInputModel);
            if (sahmieGraph == null)
            {
                res.AddError(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sahmie]);
                return res;
            }

            var subperiod = _periodQueryRepository.GetSubPeriodByIdAsync(sahmieGraph.SubPeriodId).Result;
            if (subperiod == null)
            {
                res.AddError(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod]);
                return res;
            }
            if (subperiod.ToDate > DateTime.Now)
            {
                res.AddError(_translator[TranslatorKeys.VALIDATION_ERROR_SahmieSubPeriodDateIsOver]);
                return res;
            }

            sahmieGraph.IsRegistered();
            _sahmieCommandRepository.Commit();
            return res;
        }

        public async Task<DomainBusinessResult> UpdateIsNotRegisteredInKarevan(IsNotRegisteredInKarevanCommand command)
        {
            DomainBusinessResult res = new DomainBusinessResult();
            GetSahmieGraphInputModel getServiceGraphInputModel = new()
            {
                NationalCode = command.NationalCode,
                InviteNo = command.InviteNo
            };

            var sahmieGraph = await _sahmieCommandRepository.GetGraph(getServiceGraphInputModel);
            if (sahmieGraph == null)
            {
                res.AddError(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.Sahmie]);
                return res;
            }

            var subperiod = _periodQueryRepository.GetSubPeriodByIdAsync(sahmieGraph.SubPeriodId).Result;
            if (subperiod == null)
            {
                res.AddError(_translator[TranslatorKeys.VALIDATION_ERROR_NOT_FOUND, TranslatorKeys.SubPeriod]);
                return res;
            }
            if (subperiod.ToDate > DateTime.Now)
            {
                res.AddError(_translator[TranslatorKeys.VALIDATION_ERROR_SahmieSubPeriodDateIsOver]);
                return res;
            }

            sahmieGraph.IsNotRegistered();
            _sahmieCommandRepository.Commit();
            return res;
        }
    }

}
