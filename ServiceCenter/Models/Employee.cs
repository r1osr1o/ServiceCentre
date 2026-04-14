using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="Email обязателен")]
        [EmailAddress(ErrorMessage ="Введите корректный email")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль обязателен")]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [Required(ErrorMessage = "ФИО обязательно")]
        [Display(Name = "ФИО")]
        [StringLength(200)]
        public string FullName { get; set; }

        [Required(ErrorMessage ="Телефон обязателен")]
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required]
        [StringLength(50)]
        public string Role { get; set; }

        [Display(Name = "Дата приема")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; } = DateTime.Now;

        [Display(Name = "Последний вход")]
        public DateTime? LastLogin { get; set; }

        [Display(Name = "Активен")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt {  get; set; } = DateTime.Now;

        public virtual ICollection<Order> CreatedOrders { get; set; }
        public virtual ICollection<Order> AssignedOrders { get; set; }
        public virtual ICollection<StockOperation> StockOperations { get; set; }
        public virtual ICollection<OrderStatusHistory> StatusHistories { get; set; }
        public virtual ICollection<Client> CreatedClients { get; set; }
    }
}
