namespace Sahmie.Shared.GrpcConfig.Authentication
{
    public class GrpcSettings
    {
        public GrpcApiKeySettings ApiKeySettings { get; set; }
        public string ExternalApiUrl { get; set; }
        public string CompletionInfoUrl { get; set; }
        public string AccoutingInfoUrl { get; set; }
        public string BasicInfoUrl { get; set; }
    }

}
