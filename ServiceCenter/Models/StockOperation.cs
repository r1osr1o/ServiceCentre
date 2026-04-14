using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.Models
{
    public class StockOperation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "ID запчасти")]
        public int SparePartId { get; set; }

        [Required]
        [StringLength(20)]
        public string OperationType { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Display(Name = "Дата операции")]
        public DateTime OperationDate { get; set; } = DateTime.Now;

        [Display(Name = "ID заказа")]
        public int? OrderId { get; set; }

        [Required]
        [Display(Name = "ID сотрудника")]
        public int EmployeeId { get; set; }

        [StringLength(500)]
        public string Comment { get; set; }
        //

        [ForeignKey("SparePartId")]
        public virtual SparePart SparePart { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; }
    }
}
