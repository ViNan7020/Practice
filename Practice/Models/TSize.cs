using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Practice.Models;

public partial class TSize
{
    public int FSizeId { get; set; }

    [Range(1, 60, ErrorMessage = "Размер должен быть от 1 до 60")]
    public int FSizeInstance { get; set; }

    public virtual ICollection<TStockItem> TStockItems { get; set; } = new List<TStockItem>();
}
