namespace ServiceCenter.Configurations
{
    public class StorageSettings
    {
        public string UploadPath { get; set; } = "uploads";
        public int MaxFileSizeMB { get; set; } = 5;
        public string[] AllowedExtensions { get; set; } = { ".jpg", ".jpeg", ".png", ".pdf" };
    }
}