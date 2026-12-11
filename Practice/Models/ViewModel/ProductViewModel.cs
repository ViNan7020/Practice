using Microsoft.AspNetCore.Mvc.Rendering;
using Practice.Models.ViewModelComponents;

namespace Practice.Models.ViewModel;

public sealed class ProductViewModel
{
    public IReadOnlyList<ProductComponent> ProductComponents { get; set; } = [];
    public IReadOnlyList<SelectListItem> Categories { get; set; } = [];
    public string SearchTerm { get; set; } = string.Empty;
    public int? SelectedCategoryId { get; set; }
    public string SortOrder { get; set; } = string.Empty;
    public bool CanFilter { get; set; }
}
