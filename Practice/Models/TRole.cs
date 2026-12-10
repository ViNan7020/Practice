using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Practice.Models;

public partial class TRole
{
    public int FRoleId { get; set; }

    [Required(ErrorMessage = "Название роли не указано")]
    [StringLength(50, ErrorMessage = "Название роли не должно быть длиннее 50 символов")]
    public string FRoleTitle { get; set; } = null!;

    public virtual ICollection<TUser> TUsers { get; set; } = new List<TUser>();
}