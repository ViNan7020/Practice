using Practice.Models;

namespace Practice.Data
{
    public interface IFootRepository
    {
        IQueryable<TProduct> Products { get; }
        IQueryable<TCategory> Categories { get; }
        IQueryable<TSubCategory> SubCategories { get; }
        IQueryable<TFabricator> Fabricators { get; }
        IQueryable<TStockItem> StockItems { get; }
    }
}