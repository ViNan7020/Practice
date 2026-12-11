using Practice.Models.ViewModelComponents;

namespace Practice.Models.ViewModel;

public sealed class CartViewModel
{
    public IReadOnlyList<CartItemViewModel> Items { get; set; } = [];
    public decimal Total => Items.Sum(item => item.LineTotal);
    public bool HasStockIssues => Items.Any(item => item.Quantity < 1 || item.ExceedsStock || item.UnitPrice is null);
}
