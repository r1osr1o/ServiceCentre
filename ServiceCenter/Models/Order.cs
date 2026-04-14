using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Номер заказа")]
        [StringLength(20)]
        public string OrderNumber { get; set; }

        [Required]
        [Display(Name = " ID клиента")]
        public int ClientId { get; set; }

        [Required]
        [Display(Name = "ID устройства")]
        public int DeviceId { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Принят";

        [Required(ErrorMessage = "Описание неисправности обязательно")]
        [Display(Name = "Описание неисправности")]
        [StringLength(2000)]
        public string IssueDescription { get; set; }

        [Display(Name = "Результат диагностики")]
        [StringLength(2000)]
        public string? DiagnosisResult { get; set; }

        [Display(Name = "Комментарий мастера")]
        [StringLength(2000)]
        public string MasterComment { get; set; }

        [Display(Name = " Предварительная стоимость")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal? EstimatedCost { get; set; }

        [Display(Name = "Итоговая стоимость")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? TotalCost { get; set; }

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt  { get; set; } = DateTime.Now;

        [Display(Name = "Дата обновления")]
        public DateTime? UpdatedAt { get; set; }

        [Display(Name = "Дата завершения")]
        public DateTime? CompletedAt { get; set; }

        [Required]
        [Display(Name ="Кем создан")]
        public int CreatedBy { get; set; }

        [Display(Name = " ID инженера")]
        public int? EngineerId { get; set; }

        [Display(Name = "Гарантийный срок (дней)")]
        public int WarrantyDays { get; set; } = 14;

        //
        [ForeignKey("ClientId")]
        public virtual Client Client { get; set; }
        
        [ForeignKey("DeviceId")]
        public virtual Device Device { get; set; }
        
        [ForeignKey("CreatedBy")]
        public virtual Client Creator { get; set; }
        
        [ForeignKey("EngineerId")]
        public virtual Employee Engineer {  get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
        public virtual ICollection<OrderStatusHistory> StatusHistories { get; set; }
        public virtual ICollection<StockOperation> StockOperations { get; set; }
    }
}
