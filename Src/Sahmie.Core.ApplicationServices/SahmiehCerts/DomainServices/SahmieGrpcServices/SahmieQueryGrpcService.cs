using Sahmie.Core.Contract.SahmiehCerts.DomainServices.SahmieGrpcServices;
using Sahmie.Core.Contract.SahmiehCerts.Queries;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmies;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmiesByNationalCode;
using SingelWindow.GrpcService.protos.ExternalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sahmie.Core.ApplicationServices.SahmiehCerts.DomainServices.SahmieGrpcServices
{
    public class SahmieQueryGrpcService : ISahmieQueryGrpcService
    {
        private readonly ISahmieQueryRepository _sahmieQueryRepository;

        public SahmieQueryGrpcService(ISahmieQueryRepository sahmieQueryRepository)
        {
            _sahmieQueryRepository = sahmieQueryRepository;
        }

        public async Task<GetSahmieByNationalCodeResponce> GetSahmiesByNationalCode(GetSahmieByNationalCodeQuery getSahmiesQuery)
        {
            return await _sahmieQueryRepository.GetSahmiesByNationalCodeAsync(getSahmiesQuery);
        }
    }

}
