using AutoMapper;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Sahmie.Core.Contract.SahmiehCerts.DomainServices.SahmieGrpcServices;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.GetSahmiesByNationalCode;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.RemoveKarevanDetail;
using Sahmie.Core.RequestResponse.SahmiehCerts.DomainServices.AddKarevanDetail;
using Sahmie.Endpoint.EndPoints.GrpcService.Protos;
using Serilog;
using System;
using System.Threading.Tasks;
using ILogger = Serilog.ILogger;

namespace Sahmie.Endpoint.EndPoints.GrpcService.Services
{
    public class sahmieUmrahServices : SahmieUmrahProtoService.SahmieUmrahProtoServiceBase
    {
        #region Constreuctor & DI

        private static readonly ILogger _logger = Log.ForContext(typeof(sahmieUmrahServices));
        private readonly ISahmieQueryGrpcService _sahmieQueryGrpcService;
        private readonly ISahmieCommandGrpcService _sahmieCommandGrpcService;
        private readonly IMapper _mapper;

        public sahmieUmrahServices(ISahmieQueryGrpcService sahmieQueryGrpcService,
                                    IMapper mapper,
                                    ISahmieCommandGrpcService sahmieCommandGrpcService)
        {
            _sahmieQueryGrpcService = sahmieQueryGrpcService;
            _mapper = mapper;
            _sahmieCommandGrpcService = sahmieCommandGrpcService;
        }




        #endregion Constreuctor & DI

        #region Commands
        public override async Task<Empty> AddKarevanDetail(AddKarevanDetailGrpcRequest request, ServerCallContext context)
        {
            try
            {
                var req = _mapper.Map<AddKarevanDetailCommand>(request);
                var SahmieInfo = await _sahmieCommandGrpcService.AddKarevanDetail(req);
                if (SahmieInfo == null)
                {
                    throw new RpcException(new Status(StatusCode.NotFound, $"اطلاعات سهمیه یافت نشد عمره یافت نشد"));
                }

                return new Empty();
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

       public override async Task<Empty> RemoveKarevanDetail(RemoveKarevanDetailGrpcRequest request, ServerCallContext context)
        {
            try
            {
                var req = _mapper.Map<RemoveKarevanDetailCommand>(request);
                var SahmieInfo = await _sahmieCommandGrpcService.RemoveKarevanDetail(req);
                if (SahmieInfo == null)
                {
                    throw new RpcException(new Status(StatusCode.NotFound, $"اطلاعات سهمیه یافت نشد عمره یافت نشد"));
                }

                return new Empty();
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
      
        #endregion

        #region Queries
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
        #endregion
    }
}
