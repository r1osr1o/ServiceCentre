using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.Models
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Наименование поставщика обязательно")]
        [StringLength(200)]
        public string Name { get; set; }

        [Display(Name = "Контактное лицо")]
        [StringLength(100)]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone]
        [StringLength(20)]
        public string Phone {  get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(20)]
        public string Inn {  get; set; }

        [StringLength (500)]
        public string Notes { get; set; }
        //

        public virtual ICollection<Supply> Supplies { get; set; }
    }
}
