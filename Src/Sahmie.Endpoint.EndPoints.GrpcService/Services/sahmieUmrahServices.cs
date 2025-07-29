using AutoMapper;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Sahmie.Core.Contract.SahmiehCerts.DomainServices.SahmieGrpcServices;
using Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmiesByNationalCode;
using Sahmie.Endpoint.EndPoints.GrpcService.Protos;
using Serilog;
using ILogger = Serilog.ILogger;

namespace Sahmie.Endpoint.EndPoints.GrpcService.Services
{
    public class sahmieUmrahServices: SahmieUmrahProtoService.SahmieUmrahProtoServiceBase
    {
        #region Constreuctor & DI

        private static readonly ILogger _logger = Log.ForContext(typeof(sahmieUmrahServices));
        private readonly ISahmieQueryGrpcService _sahmieQueryGrpcService;
        private readonly IMapper _mapper;

        public sahmieUmrahServices(ISahmieQueryGrpcService sahmieQueryGrpcService,
                                    IMapper mapper)
        {
            _sahmieQueryGrpcService = sahmieQueryGrpcService;
            _mapper = mapper;
        }




        #endregion Constreuctor & DI


        public override async Task<GetSahmieByNationalCodeGrpcResponse> GetSahmieByNationalCode(GetSahmieByNationalCodeGrpcRequest request, ServerCallContext context)
        {
            try
            {
                var req = _mapper.Map<GetSahmieByNationalCodeQuery>(request);
                var SahmieInfo = await _sahmieQueryGrpcService.GetSahmiesByNationalCode(req);
                if (SahmieInfo == null)
                {
                    throw new RpcException(new Status(StatusCode.NotFound, $"اطلاعات سهمیه یافت نشد عمره یافت نشد"));
                }

                return _mapper.Map<GetSahmieByNationalCodeGrpcResponse>(SahmieInfo);
            }
            catch (RpcException rpcex)
            {
                throw rpcex;

            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.FailedPrecondition, ex.Message));
            }
        }
    }
}
