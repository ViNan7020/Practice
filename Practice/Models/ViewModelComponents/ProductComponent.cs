namespace Practice.Models.ViewModelComponents;

public sealed class ProductComponent
{
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = string.Empty;
    public string ProductFabricator { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string ProductCompound { get; set; } = string.Empty;
    public string ProductCategory { get; set; } = string.Empty;
    public string ProductSubCategory { get; set; } = string.Empty;
    public decimal? OriginalPrice { get; set; }
    public decimal? ProductPrice { get; set; }
    public bool HasDiscount { get; set; }
    public int ProductStockCount { get; set; }
    public string ProductImageUrl { get; set; } = string.Empty;

    public string StockAvailability => ProductStockCount > 5 ? "Много" : "Мало";
    public bool IsLowStock => ProductStockCount <= 3;
}
