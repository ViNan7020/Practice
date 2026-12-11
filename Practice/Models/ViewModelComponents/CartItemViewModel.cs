namespace Practice.Models.ViewModelComponents;

public sealed class CartItemViewModel
{
    public int StockItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = string.Empty;
    public string Fabricator { get; set; } = string.Empty;
    public int Size { get; set; }
    public int Quantity { get; set; }
    public int AvailableCount { get; set; }
    public decimal? UnitPrice { get; set; }
    public string ImageUrl { get; set; } = string.Empty;

    public decimal LineTotal => (UnitPrice ?? 0m) * Quantity;
    public bool ExceedsStock => Quantity > AvailableCount;
}
