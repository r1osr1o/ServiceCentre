using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;

namespace ServiceCenter.Models
{
    public class Supply
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "ID поставщика")]
        public int SupplierId { get; set; }

        [Required]
        [Display(Name = "ID запчасти")]
        public int SparePartId { get; set; }

        [Display(Name = "Дата поставки")]
        public DateTime SupplyDate { get; set; } = DateTime.Now;

        [Required]
        public int Quantity { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PurchasePrice { get; set; }

        [Display(Name = "Номер накладной")]
        [StringLength(50)]
        public string InvoiceNumber { get; set; }

        [Display(Name = "Сумма")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? TotalAmount { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }
        //
        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; }

        [ForeignKey("SparePartId")]
        public virtual SparePart SparePart { get; set; }
    }
}
