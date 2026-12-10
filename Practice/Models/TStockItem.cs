using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Practice.Models;

public partial class TStockItem
{
    public int FStockItemId { get; set; }

    public int FStockItemProductId { get; set; }

    public int FStockItemSizeId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
    public int FStockItemCount { get; set; }

    [Required(ErrorMessage = "Товар не указан")]
    public virtual TProduct FStockItemProduct { get; set; } = null!;

    [Required(ErrorMessage = "Размер не указан")]
    public virtual TSize FStockItemSize { get; set; } = null!;

    public virtual ICollection<TOrderCompound> TOrderCompounds { get; set; } = new List<TOrderCompound>();
}
