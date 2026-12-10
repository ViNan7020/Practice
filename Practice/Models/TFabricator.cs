using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Practice.Models;

public partial class TFabricator
{
    public int FFabricatorId { get; set; }

    [Required(ErrorMessage = "Название производителя не указано")]
    [StringLength(50, ErrorMessage = "Название производителя не должно быть длиннее 50 символов")]
    public string FFabricatorTitle { get; set; } = null!;

    public virtual ICollection<TProduct> TProducts { get; set; } = new List<TProduct>();
}