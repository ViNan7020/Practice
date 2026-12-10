using Practice.Models.ViewModelComponents;

namespace Practice.Models.ViewModel
{
    public class ProductViewModel
    {
        public IEnumerable<ProductComponent> ProductComponents { get; set; }
            = Enumerable.Empty<ProductComponent>();
    }
}
