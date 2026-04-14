using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.Models
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "ID клиента")]
        public int? ClientId { get; set; }

        [Display(Name = "ID сотрудника")]
        public int? EmployeeId { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(1000)]
        public string Message { get; set; }

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;

        [Display(Name = "Дата прочтения")]
        public DateTime? ReadAt { get; set; }
    }
}
