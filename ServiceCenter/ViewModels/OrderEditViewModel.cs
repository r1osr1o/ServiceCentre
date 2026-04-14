using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.ViewModels
{
    public class OrderEditViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }

        // Информация о клиенте
        public int ClientId { get; set; }

        [Required(ErrorMessage = "ФИО клиента обязательно")]
        public string ClientFullName { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone]
        public string ClientPhone { get; set; }

        [EmailAddress]
        public string ClientEmail { get; set; }

        // Информация об устройстве
        public int DeviceId { get; set; }

        [Required(ErrorMessage = "Тип устройства обязателен")]
        public string DeviceType { get; set; }

        [Required(ErrorMessage = "Бренд обязателен")]
        public string DeviceBrand { get; set; }

        [Required(ErrorMessage = "Модель обязательна")]
        public string DeviceModel { get; set; }

        public string SerialNumber { get; set; }
        public string Imei { get; set; }

        // Информация о заказе
        [Required(ErrorMessage = "Описание неисправности обязательно")]
        public string IssueDescription { get; set; }

        [Required(ErrorMessage = "Статус обязателен")]
        public string Status { get; set; }

        [Display(Name = "Предварительная стоимость")]
        public decimal? EstimatedCost { get; set; }

        [Display(Name = "Итоговая стоимость")]
        public decimal? TotalCost { get; set; }

        [Display(Name = "Инженер")]
        public int? EngineerId { get; set; }

        [Display(Name = "Комментарий мастера")]
        public string MasterComment { get; set; }

        [Display(Name = "Результат диагностики")]
        public string DiagnosisResult { get; set; }
    }
}