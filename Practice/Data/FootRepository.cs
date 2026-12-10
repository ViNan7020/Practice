using Practice.Models;

namespace Practice.Data
{
    public class FootRepository : IFootRepository
    {
        private ShoesContext _dbContext;
        public FootRepository(ShoesContext storeDbContext) {
            _dbContext = storeDbContext;
        }
        public IQueryable<TProduct> Products => _dbContext.TProducts;
        public IQueryable<TCategory> Categories => _dbContext.TCategories;
        public IQueryable<TSubCategory> SubCategories => _dbContext.TSubCategories;
        public IQueryable<TFabricator> Fabricators => _dbContext.TFabricators;
        public IQueryable<TStockItem> StockItems => _dbContext.TStockItems;
    }
}
