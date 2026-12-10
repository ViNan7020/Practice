using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Practice.Models;

public partial class TProduct
{
    public int FProductId { get; set; }

    [Required(ErrorMessage = "Название товара не указано")]
    [StringLength(255, ErrorMessage = "Название товара не должно быть длиннее 255 символов")]
    public string FProductTitle { get; set; } = null!;

    public int FFabricatorId { get; set; }

    public int FCategoryId { get; set; }

    public int FSubCategory { get; set; }

    [Required(ErrorMessage = "Описание товара не указано")]
    [StringLength(255, ErrorMessage = "Описание не должно быть длиннее 255 символов")]
    public string FProductDescription { get; set; } = null!;

    [Required(ErrorMessage = "Состав товара не указан")]
    [StringLength(255, ErrorMessage = "Состав не должен быть длиннее 255 символов")]
    public string FProductCompound { get; set; } = null!;

    [Range(1, 10000000, ErrorMessage = "Цена должна быть от 1 до 10 000 000")]
    public decimal FProductCast { get; set; }

    [Required(ErrorMessage = "Изображение товара не указано")]
    [StringLength(255, ErrorMessage = "Путь к изображению не должен быть длиннее 255 символов")]
    public string FProductImage { get; set; } = null!;

    [Required(ErrorMessage = "Категория не указана")]
    public virtual TCategory FCategory { get; set; } = null!;

    [Required(ErrorMessage = "Производитель не указан")]
    public virtual TFabricator FFabricator { get; set; } = null!;

    [Required(ErrorMessage = "Подкатегория не указана")]
    public virtual TSubCategory FSubCategoryNavigation { get; set; } = null!;

    public virtual ICollection<TStockItem> TStockItems { get; set; } = new List<TStockItem>();
}
