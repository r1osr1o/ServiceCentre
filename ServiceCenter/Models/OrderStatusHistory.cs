using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.Models
{
    public class OrderStatusHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "ID заказа")]
        public int OrderId { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; }

        [Display(Name = "Дата изменения")]
        public DateTime ChangedAt { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "ID сотрудника")]
        public int? EmployeeId { get; set; }

        [StringLength(500)]
        public string Comment { get; set; }

        //

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; }
    }
}
