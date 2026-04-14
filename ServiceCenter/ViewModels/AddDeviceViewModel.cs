using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.ViewModels
{
    public class AddDeviceViewModel
    {
        public string Type { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Imei { get; set; }
        public string Appearance { get; set; }
        public string Equipment { get; set; }
        public string Password { get; set; }
        public string Notes { get; set; }
    }
}