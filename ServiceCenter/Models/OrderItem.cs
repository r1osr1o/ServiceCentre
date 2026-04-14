using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = " ID заказа")]
        public int OrderId { get; set; }

        [Required]
        [StringLength(20)]
        public string ItemType { get; set; }

        [Required(ErrorMessage = "Наименование обязательно")]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        public int Quantity { get; set; } = 1;

        [Required]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Display(Name = "ID запчасти")]
        public int? SparePartId { get; set; }
        //

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("SparePartId")]
        public virtual SparePart SparePart { get; set; }
    }
}
