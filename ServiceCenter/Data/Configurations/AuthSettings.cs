namespace ServiceCenter.Configurations
{
    public class AuthSettings
    {
        public string JwtSecret { get; set; }
        public string JwtIssuer { get; set; } = "ServiceCenter";
        public string JwtAudience { get; set; } = "ServiceCenterUsers";
        public int JwtExpireDays { get; set; } = 7;
        public int CookieExpireDays { get; set; } = 7;
        public bool RequireConfirmedEmail { get; set; } = false;
        public bool RequireConfirmedPhone { get; set; } = false;
    }
}