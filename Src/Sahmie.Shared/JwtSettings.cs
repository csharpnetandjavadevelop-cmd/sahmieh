namespace Sahmie.Shared
{
    public class JwtSettings
    {
        public bool CheckJwtValidation { get; set; }
        public bool ValidateToken { get; set; }
        public bool ValidateIssuerSigningKey { get; set; }
        public string IssuerSigningKeyAddress { get; set; }
        public string IssuerSigningKeyPass { get; set; }
        public bool ValidateIssuer { get; set; }
        public string ValidIssuer { get; set; }
        public bool ValidateAudience { get; set; }
        public string ValidAudience { get; set; }
        public bool RequireExpirationTime { get; set; }
        public bool ValidateLifetime { get; set; }
        public string Key { get; set; }
        public int TokenTimeInMintue { get; set; }

    }
}
