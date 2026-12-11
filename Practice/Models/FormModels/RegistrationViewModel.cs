using System.ComponentModel.DataAnnotations;

namespace Practice.Models.FormModels;

public sealed class RegistrationViewModel
{
    [Required(ErrorMessage = "Введите логин.")]
    [StringLength(255, MinimumLength = 3, ErrorMessage = "Логин должен содержать от 3 до 255 символов.")]
    [RegularExpression("^[A-Za-z0-9._-]+$", ErrorMessage = "Логин может содержать латинские буквы, цифры, точку, дефис и подчёркивание.")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите имя.")]
    [StringLength(25, ErrorMessage = "Имя не должно быть длиннее 25 символов.")]
    [RegularExpression("^[A-Za-zА-Яа-яЁё' -]+$", ErrorMessage = "Имя может содержать только буквы, пробел, дефис и апостроф.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите фамилию.")]
    [StringLength(25, ErrorMessage = "Фамилия не должна быть длиннее 25 символов.")]
    [RegularExpression("^[A-Za-zА-Яа-яЁё' -]+$", ErrorMessage = "Фамилия может содержать только буквы, пробел, дефис и апостроф.")]
    public string SecondName { get; set; } = string.Empty;

    [StringLength(25, ErrorMessage = "Отчество не должно быть длиннее 25 символов.")]
    [RegularExpression("^$|^[A-Za-zА-Яа-яЁё' -]+$", ErrorMessage = "Отчество может содержать только буквы, пробел, дефис и апостроф.")]
    public string? LastName { get; set; }
}
