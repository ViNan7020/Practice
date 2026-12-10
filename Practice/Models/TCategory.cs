using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Practice.Models;

public partial class TCategory
{
    public int FCategoryId { get; set; }

    [Required(ErrorMessage = "Название категории не указано")]
    [StringLength(50, ErrorMessage = "Название категории не должно быть длиннее 50 символов")]
    public string FCategoryTitle { get; set; } = null!;

    public virtual ICollection<TProduct> TProducts { get; set; } = new List<TProduct>();
}
