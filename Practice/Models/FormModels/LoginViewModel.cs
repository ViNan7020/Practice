using System.ComponentModel.DataAnnotations;

namespace Practice.Models.FormModels;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Введите логин.")]
    [StringLength(255, MinimumLength = 3, ErrorMessage = "Логин должен содержать от 3 до 255 символов.")]
    [RegularExpression(@"^\S+$", ErrorMessage = "Логин не должен содержать пробелов.")]
    public string Login { get; set; } = string.Empty;
}
