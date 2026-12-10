using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Practice.Models;

public partial class TSubCategory
{
    public int FSubCategoryId { get; set; }

    [Required(ErrorMessage = "Название подкатегории не указано")]
    [StringLength(50, ErrorMessage = "Название подкатегории не должно быть длиннее 50 символов")]
    public string FSubCategoryTitle { get; set; } = null!;

    public virtual ICollection<TProduct> TProducts { get; set; } = new List<TProduct>();
}