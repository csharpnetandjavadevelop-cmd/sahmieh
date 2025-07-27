using Grpc.Core;
using Grpc.Core.Interceptors;
using Microsoft.Extensions.Options;
using Serilog;
namespace Sahmie.Shared.GrpcConfig.Authentication
{
    public class AuthInterceptor : Interceptor
    {
        private readonly GrpcApiKeySettings _apiKeySettings;
        private static readonly ILogger _logger = Log.ForContext(typeof(AuthInterceptor));

        public AuthInterceptor(IOptions<GrpcSettings> options)
        {
            _apiKeySettings = options.Value.ApiKeySettings;
        }
        public override AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncUnaryCallContinuation<TRequest, TResponse> continuation)
        {
            var headers = context.Options.Headers ?? new Metadata();
            headers.Add(_apiKeySettings.ApiKeyHeaderName, _apiKeySettings.ValidApiKey);
            var newcontext = new ClientInterceptorContext<TRequest, TResponse>(context.Method, context.Host, new CallOptions(headers));
            _logger.Information("AuthInterceptor_AsyncUnaryCall :   {@request}  ", request);
            _logger.Information("AuthInterceptor_AsyncUnaryCall :   {@headers}  ", headers);
            _logger.Information("AuthInterceptor_AsyncUnaryCall :   {@newcontext}  ", newcontext);
            return base.AsyncUnaryCall(request, newcontext, continuation);
        }

    }
}


