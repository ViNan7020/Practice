using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations;
using Practice.Data;
using Practice.Models;
using Practice.Models.ViewModel;
using Practice.Models.ViewModelComponents;
using System.Diagnostics;

namespace Practice.Controllers
{
    public class CatalogController : Controller
    {
        IFootRepository repos;

        public CatalogController(IFootRepository repository)
        {
            repos = repository;
        }
        public IActionResult Index()
        {
            List<ProductComponent> productComponents = new List<ProductComponent>();
            foreach (var item in repos.Products)
            {
                ProductComponent temp = new ProductComponent()
                {
                    ProductId = item.FProductId,
                    ProductTitle = item.FProductTitle,
                    ProductDescription = item.FProductDescription,
                    ProductFabricator = repos.Fabricators.Where(x => x.FFabricatorId == item.FFabricatorId).FirstOrDefault() != null ? 
                        repos.Fabricators.Where(x => x.FFabricatorId == item.FFabricatorId).FirstOrDefault().FFabricatorTitle : "",
                    ProductCast = item.FProductCast,
                    ProductCategories = repos.Categories.Where(x => x.FCategoryId == item.FCategoryId).FirstOrDefault() != null ?
                        repos.Categories.Where(x => x.FCategoryId == item.FCategoryId).FirstOrDefault().FCategoryTitle : "",
                    ProductSubCategories = repos.SubCategories.Where(x => x.FSubCategoryId == item.FSubCategory).FirstOrDefault() != null ?
                        repos.SubCategories.Where(x => x.FSubCategoryId == item.FSubCategory).FirstOrDefault().FSubCategoryTitle : "",
                    ProductStorckItemCount = repos.StockItems.Where(x => x.FStockItemProductId == item.FProductId).FirstOrDefault() != null ?
                        repos.StockItems.Where(x => x.FStockItemProductId == item.FProductId).FirstOrDefault().FStockItemCount : 0,
                    ProductImageRoote = item.FProductImage
                };
                productComponents.Add(temp);
            }

            return View(new ProductViewModel
            {
                ProductComponents = productComponents
            });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
