using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Practice.Models;

public partial class TUser
{
    public int FUserId { get; set; }

    [Required(ErrorMessage = "Фамилия не указана")]
    [StringLength(25, ErrorMessage = "Фамилия не должна быть длиннее 25 символов")]
    [RegularExpression(@"^[\p{L}\-' ]+$", ErrorMessage = "Фамилия может содержать только буквы, пробел и дефис")]
    public string FSecondName { get; set; } = null!;

    [Required(ErrorMessage = "Имя не указано")]
    [StringLength(25, ErrorMessage = "Имя не должно быть длиннее 25 символов")]
    [RegularExpression(@"^[\p{L}\-' ]+$", ErrorMessage = "Имя может содержать только буквы, пробел и дефис")]
    public string FFirstName { get; set; } = null!;

    [StringLength(25, ErrorMessage = "Отчество не должно быть длиннее 25 символов")]
    [RegularExpression(@"^[\p{L}\-' ]+$", ErrorMessage = "Отчество может содержать только буквы, пробел и дефис")]
    public string? FLastName { get; set; }

    [Required(ErrorMessage = "Логин не указан")]
    [StringLength(255, MinimumLength = 3, ErrorMessage = "Логин должен содержать от 3 до 255 символов")]
    [RegularExpression(@"^\S+$", ErrorMessage = "Логин не должен содержать пробелов")]
    public string FLogin { get; set; } = null!;

    public int FRoleId { get; set; }

    [Required(ErrorMessage = "Роль не указана")]
    public virtual TRole FRole { get; set; } = null!;

    public virtual ICollection<TOrder> TOrders { get; set; } = new List<TOrder>();
}
