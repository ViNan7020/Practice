using Practice.Models.ViewModelComponents;

namespace Practice.Models.ViewModel;

public sealed class ProductDetailsViewModel
{
    public ProductComponent Product { get; set; } = new();
    public IReadOnlyList<int> SizeRange { get; set; } = [];
    public IReadOnlyList<StockOptionViewModel> StockOptions { get; set; } = [];
}
