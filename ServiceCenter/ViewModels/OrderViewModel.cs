using ServiceCenter.Models;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.ViewModels
{
    public class OrderViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public decimal? TotalCost { get; set; }

        public int ClientId { get; set; }
        public string ClientFullName { get; set; }
        public string ClientPhone { get; set; }
        public string ClientEmail { get; set; }

        public int DeviceId { get; set; }
        public string DeviceType { get; set; }
        public string DeviceBrand { get; set; }
        public string DeviceModel { get; set; }
        public string SerialNumber { get; set; }

        public string IssueDescription { get; set; }
        public string DiagnosisResult { get; set; }
        public string MasterComment { get; set; }
        public decimal? EstimatedCost { get; set; }

        public string CreatedBy { get; set; }
        public string EngineerName { get; set; }
        public int? EngineerId { get; set; }

        public List<OrderItemViewModel> Items { get; set; }
        public List<OrderStatusHistoryViewModel> StatusHistory { get; set; }
    }

    public class OrderItemViewModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int? SparePartId { get; set; }
    }

    public class OrderStatusHistoryViewModel
    {
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public DateTime ChangedAt { get; set; }
        public string ChangedBy { get; set; }
        public string Comment { get; set; }
    }

    public class OrderCreateViewModel
    {
        public int? ClientId { get; set; }

        [Required(ErrorMessage = "ФИО клиента обязательно")]
        public string ClientFullName { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone]
        public string ClientPhone { get; set; }

        [EmailAddress]
        public string ClientEmail { get; set; }

        public int? DeviceId { get; set; }

        [Required(ErrorMessage = "Тип устройства обязателен")]
        public string DeviceType { get; set; }

        [Required(ErrorMessage = "Бренд обязателен")]
        public string DeviceBrand { get; set; }

        [Required(ErrorMessage = "Модель обязательна")]
        public string DeviceModel { get; set; }

        public string SerialNumber { get; set; }
        public string Imei { get; set; }
        public string Equipment { get; set; }

        [Required(ErrorMessage = "Описание неисправности обязательно")]
        public string IssueDescription { get; set; }

        public decimal? EstimatedCost { get; set; }

        public List<OrderItemViewModel> Items { get; set; } = new List<OrderItemViewModel>();
        public List<SparePartViewModel> AvailableSpareParts { get; set; }
        public List<ServicePriceViewModel> AvailableServices { get; set; }
    }

    public class SparePartViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Article { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int MinQuantity { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public string Location { get; set; }
        public string? StatusColor { get; set; }
        public string? Status {  get; set; }
        public string Supplier {  get; set; }
       
    }

    public class ServicePriceViewModel
    {
        public int Id {  set; get; }
        public string Name {  set; get; }
        public decimal Price {  set; get; }
    }

    public class StockOperationViewModel
    {
        public int Id { get; set; }
        public string OperationType { get; set; }
        public int Quantity { get; set; }
        public DateTime OperationDate { get; set; }
        public string OrderNumber { get; set; }
        public string EmployeeName { get; set; }
        public string Comment { get; set; }
    }
}
