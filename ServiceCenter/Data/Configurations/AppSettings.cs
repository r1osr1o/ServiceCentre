namespace ServiceCenter.Configurations
{
    public class AppSettings
    {
        public string SiteName { get; set; } = "ServiceCenter Pro";
        public string SiteUrl { get; set; } = "https://localhost:7001";
        public string AdminEmail { get; set; } = "admin@service.ru";
        public int ItemsPerPage { get; set; } = 10;
        public int DefaultWarrantyDays { get; set; } = 14;
        public decimal DefaultDiagnosticPrice { get; set; } = 0;
        public bool EnableClientRegistration { get; set; } = true;
        public bool EnableEmailNotifications { get; set; } = false;
    }
}