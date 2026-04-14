using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.ViewModels
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }

        [Display(Name = "ФИО")]
        public string FullName { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = " Телефон")]
        public string Phone { get; set; }

        [Display(Name = "Роль")]
        public string Role { get; set; }

        [Display(Name = "Дата приема")]
        public DateTime HireDate { get; set; }

        [Display(Name = "Активен")]
        public bool IsActive { get; set; }
        [Display(Name = "Последний вход")]
        public DateTime? LastLogin { get; set; }
    }

    public class EmployeeCreateViewModel
    {
        [Required(ErrorMessage = "ФИО обязательно")]
        [StringLength(200)]
        [Display(Name = "ФИО")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Пароль обязателен")]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Подтверждение пароля обязательно")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Пароль не совпадают")]
        [Display(Name = "Подтверждение пароля")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Роль обязательна")]
        [Display(Name = "Роль")]
        public string Role {  get; set; }
    } 
}
