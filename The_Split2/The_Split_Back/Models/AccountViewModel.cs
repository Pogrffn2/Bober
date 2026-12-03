using System.ComponentModel.DataAnnotations;

namespace WebApplication7.Models
{
    public class AccountViewModel
    {
        // === Общие поля для Входа и Регистрации ===

        [Required(ErrorMessage = "Поле Логин обязательно для заполнения.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Логин должен быть от 3 до 20 символов.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Поле Пароль обязательно для заполнения.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен быть не менее 6 символов.")]
        public string Password { get; set; }


        // === Поля только для Регистрации ===
        // Знак '?' означает, что при Входе эти поля могут оставаться пустыми (null)

        [Required(ErrorMessage = "Поле Email обязательно для заполнения.")] // Делаем обязательным при регистрации
        [EmailAddress(ErrorMessage = "Некорректный формат Email адреса.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@(gmail\.com|mail\.ru|yandex\.ru|outlook\.com|bk\.ru)$",
            ErrorMessage = "Разрешены только почтовые ящики Gmail, Mail.ru, Yandex или Outlook.")]
        public string? Email { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Пароли не совпадают.")]
        public string? ConfirmPassword { get; set; }
    }
}

