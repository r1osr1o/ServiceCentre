using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.ViewModels
{
    public class UpdateProfileViewModel
    {
        [Required(ErrorMessage = "ФИО обязательно")]
        [Display(Name = "ФИО")]
        [StringLength(200)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        [Display(Name = "Телефон")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Введите корректный email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Адрес")]
        [StringLength(500)]
        public string Address { get; set; }

        [Display(Name = "Новый пароль")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен быть не менее 6 символов")]
        public string NewPassword { get; set; }

        [Display(Name = "Подтверждение пароля")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; }
    }
}