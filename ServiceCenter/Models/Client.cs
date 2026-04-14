using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "ФИО обязательно")]
        [Display(Name = "ФИО")]
        [StringLength(200)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        [StringLength(20)]
        public string Phone {  get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Display(Name = "Примечания")]
        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [Display(Name = "Дата регестрации")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Кем создан")]
        public int? CreatedBy { get; set; }

        [ForeignKey("CreatedBy")]
        public virtual Employee Creator { get; set; }
        public virtual ICollection<Device> Devices { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Order> CreatedOrders { get; set; }
    }
}
