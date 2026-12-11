using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Practice.Models;

public partial class TOrderCompound
{
    public int FOrderCompoundId { get; set; }

    public int FOrderId { get; set; }

    public int FStockItemId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Количество в заказе должно быть больше нуля")]
    public int FStockItemCount { get; set; }

    [Required(ErrorMessage = "Заказ не указан")]
    public virtual TOrder FOrder { get; set; } = null!;

    [Required(ErrorMessage = "Позиция склада не указана")]
    public virtual TStockItem FStockItem { get; set; } = null!;
}
