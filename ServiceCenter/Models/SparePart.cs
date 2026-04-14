using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.Models
{
    public class SparePart
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Артикул обязателен")]
        [StringLength(50)]
        public string Article { get; set; }

        [Required(ErrorMessage = "Наименование обязательно")]
        [StringLength(200)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Категория обязательна")]
        [StringLength(100)]
        public string Category { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

       

        
        [Display(Name = "Цена продажи")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal SellingPrice { get; set; }

        [Required]
        [Display(Name = " Цена закупки")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PurchasePrice { get; set; }

        
        public int Quantity { get; set; } = 0;

        
        [Display(Name = "Минимальный остаток")]
        public int MinQuantity { get; set; } = 1;

        [Display(Name = "Место хранения")]
        [StringLength(50)]
        public string Location {  get; set; }

        [StringLength(200)]
        public string Supplier {  get; set; }

        [Display(Name = "Дата добавления")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        //

        public virtual ICollection<OrderItem> OrderItems { get; set; }
        public virtual ICollection<StockOperation> StockOperations { get; set; }
    }
}
