using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.ViewModels
{
    public class ClientViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone {  get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Createdby { get; set; }

        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public int ActiveOrders { get; set; }

        public List<DeviceViewModel> Devices { get; set; }
        public List<OrderSummaryViewModel>? RecentOrders { get; set; }
    }

    public class DeviceViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Тип устройства обязателен")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Бренд обязателен")]
        public string Brand { get; set; }


        public string Model { get; set; }

        public string? SerialNumber { get; set; }
        public string Imei { get; set; }
        public string? Appearance { get; set; }
        public string? Equipment { get; set; }
        public string Password { get; set; }
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; }
        public int OrdersCount { get; set; }
        public string? LastOrderStatus { get; set; }
    }

    public class OrderSummaryViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public DateTime CreatedAt { get; set;  }
        public decimal? TotalCost { get; set; }
        public string DeviceName { get; set; }
    }
}
