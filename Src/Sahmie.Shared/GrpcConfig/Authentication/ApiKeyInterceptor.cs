using Grpc.Core;
using Grpc.Core.Interceptors;
using Microsoft.Extensions.Options;
using Serilog;

namespace Sahmie.Shared.GrpcConfig.Authentication
{
    public class ApiKeyInterceptor : Interceptor
    {
        private static readonly ILogger _logger = Log.ForContext(typeof(ApiKeyInterceptor));

        private readonly GrpcApiKeySettings _apiKeySettings;

        public ApiKeyInterceptor(IOptions<GrpcSettings> options)
        {
            _apiKeySettings = options.Value.ApiKeySettings;
        }

        public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
            TRequest request,
            ServerCallContext context,
            UnaryServerMethod<TRequest, TResponse> continuation)
        {
            _logger.Information("ApiKeyInterceptor_UnaryServerHandler :   {@request}  ", request);
            _logger.Information("ApiKeyInterceptor_UnaryServerHandler :   {@context}  ", context);

            if (!context.RequestHeaders.Any(h => h.Key == _apiKeySettings.ApiKeyHeaderName && h.Value == _apiKeySettings.ValidApiKey))
            {
                throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid API key."));
            }

            return await base.UnaryServerHandler(request, context, continuation);
        }
    }

}
