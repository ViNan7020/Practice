using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practice.Data;
using Practice.Models;
using Practice.Models.ViewModel;
using Practice.Models.ViewModelComponents;

namespace Practice.Controllers;

public sealed class CatalogController : Controller
{
    private const string CartSessionKey = "Practice.Cart";
    private readonly ShoesContext _context;
    private readonly IWebHostEnvironment _environment;

    public CatalogController(ShoesContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, string? sortOrder)
    {
        var canFilter = User.Identity?.IsAuthenticated == true;
        if (!canFilter)
        {
            search = null;
            categoryId = null;
            sortOrder = null;
        }

        var productsQuery = _context.TProducts
            .AsNoTracking()
            .Include(product => product.FCategory)
            .Include(product => product.FFabricator)
            .Include(product => product.FSubCategoryNavigation)
            .Include(product => product.TStockItems)
            .AsQueryable();

        if (categoryId.HasValue)
            productsQuery = productsQuery.Where(product => product.FCategoryId == categoryId.Value);

        var products = await productsQuery.ToListAsync();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            products = products.Where(product =>
                product.FProductTitle.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                product.FProductDescription.Contains(term, StringComparison.CurrentCultureIgnoreCase)).ToList();
        }

        var discountedProductIds = await GetDiscountedProductIdsAsync();
        var components = products
            .Select(product => BuildProductComponent(product, discountedProductIds))
            .ToList();

        components = sortOrder switch
        {
            "priceAsc" => components.OrderBy(product => product.ProductPrice is null)
                .ThenBy(product => product.ProductPrice).ToList(),
            "priceDesc" => components.OrderBy(product => product.ProductPrice is null)
                .ThenByDescending(product => product.ProductPrice).ToList(),
            _ => components.OrderBy(product => product.ProductTitle).ToList()
        };

        var categories = canFilter
            ? await _context.TCategories.AsNoTracking()
                .OrderBy(category => category.FCategoryTitle)
                .Select(category => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = category.FCategoryId.ToString(),
                    Text = category.FCategoryTitle
                })
                .ToListAsync()
            : [];

        return View(new ProductViewModel
        {
            ProductComponents = components,
            Categories = categories,
            SearchTerm = search ?? string.Empty,
            SelectedCategoryId = categoryId,
            SortOrder = sortOrder ?? string.Empty,
            CanFilter = canFilter
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.TProducts
            .AsNoTracking()
            .Include(item => item.FCategory)
            .Include(item => item.FFabricator)
            .Include(item => item.FSubCategoryNavigation)
            .Include(item => item.TStockItems)
                .ThenInclude(stockItem => stockItem.FStockItemSize)
            .FirstOrDefaultAsync(item => item.FProductId == id);

        if (product is null)
            return NotFound();

        var discountedProductIds = await GetDiscountedProductIdsAsync();
        var sizeRange = product.TStockItems
            .Select(stockItem => stockItem.FStockItemSize.FSizeInstance)
            .Distinct()
            .OrderBy(size => size)
            .ToList();
        var stockOptions = product.TStockItems
            .Where(stockItem => stockItem.FStockItemCount > 0)
            .OrderBy(stockItem => stockItem.FStockItemSize.FSizeInstance)
            .Select(stockItem => new StockOptionViewModel
            {
                StockItemId = stockItem.FStockItemId,
                Size = stockItem.FStockItemSize.FSizeInstance,
                AvailableCount = stockItem.FStockItemCount
            })
            .ToList();

        return View(new ProductDetailsViewModel
        {
            Product = BuildProductComponent(product, discountedProductIds),
            SizeRange = sizeRange,
            StockOptions = stockOptions
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int stockItemId, int quantity)
    {
        var stockItem = await _context.TStockItems
            .AsNoTracking()
            .Include(item => item.FStockItemProduct)
            .FirstOrDefaultAsync(item => item.FStockItemId == stockItemId);

        if (stockItem is null)
            return NotFound();

        if (quantity < 1)
        {
            TempData["ErrorMessage"] = "Укажите количество не менее одной пары.";
            return RedirectToAction(nameof(Details), new { id = stockItem.FStockItemProductId });
        }

        if (stockItem.FStockItemProduct.FProductCast <= 0)
        {
            TempData["ErrorMessage"] = "У этого товара не указана корректная цена, поэтому его нельзя заказать.";
            return RedirectToAction(nameof(Details), new { id = stockItem.FStockItemProductId });
        }

        var cart = ReadCart();
        var line = cart.FirstOrDefault(item => item.StockItemId == stockItemId);
        var requestedQuantity = (line?.Quantity ?? 0) + quantity;

        if (requestedQuantity > stockItem.FStockItemCount)
        {
            TempData["ErrorMessage"] = $"На складе осталось {stockItem.FStockItemCount} пар выбранного размера.";
            return RedirectToAction(nameof(Details), new { id = stockItem.FStockItemProductId });
        }

        if (line is null)
            cart.Add(new CartLine { StockItemId = stockItemId, Quantity = quantity });
        else
            line.Quantity = requestedQuantity;

        SaveCart(cart);
        TempData["SuccessMessage"] = "Товар добавлен в заказ.";
        return RedirectToAction(nameof(Cart));
    }

    [Authorize]
    public async Task<IActionResult> Cart()
    {
        var cart = ReadCart();
        if (cart.Count == 0)
            return View(new CartViewModel());

        var stockItemIds = cart.Select(item => item.StockItemId).Distinct().ToList();
        var stockItems = await _context.TStockItems
            .AsNoTracking()
            .Where(item => stockItemIds.Contains(item.FStockItemId))
            .Include(item => item.FStockItemProduct)
                .ThenInclude(product => product.FCategory)
            .Include(item => item.FStockItemProduct)
                .ThenInclude(product => product.FFabricator)
            .Include(item => item.FStockItemSize)
            .ToListAsync();

        var discountedProductIds = await GetDiscountedProductIdsAsync();
        var stockById = stockItems.ToDictionary(item => item.FStockItemId);
        var validLines = new List<CartLine>();
        var items = new List<CartItemViewModel>();

        foreach (var line in cart)
        {
            if (!stockById.TryGetValue(line.StockItemId, out var stockItem))
                continue;

            validLines.Add(line);
            var product = stockItem.FStockItemProduct;
            decimal? unitPrice = product.FProductCast > 0
                ? discountedProductIds.Contains(product.FProductId)
                    ? decimal.Round(product.FProductCast * 0.75m, 2)
                    : product.FProductCast
                : null;

            items.Add(new CartItemViewModel
            {
                StockItemId = stockItem.FStockItemId,
                ProductId = product.FProductId,
                ProductTitle = product.FProductTitle,
                Fabricator = product.FFabricator.FFabricatorTitle,
                Size = stockItem.FStockItemSize.FSizeInstance,
                Quantity = line.Quantity,
                AvailableCount = stockItem.FStockItemCount,
                UnitPrice = unitPrice,
                ImageUrl = GetProductImageUrl(product.FProductImage)
            });
        }

        if (validLines.Count != cart.Count)
            SaveCart(validLines);

        return View(new CartViewModel { Items = items });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int stockItemId)
    {
        var cart = ReadCart();
        cart.RemoveAll(item => item.StockItemId == stockItemId);
        SaveCart(cart);
        TempData["InfoMessage"] = "Позиция удалена из заказа.";
        return RedirectToAction(nameof(Cart));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CancelOrder()
    {
        SaveCart([]);
        TempData["InfoMessage"] = "Оформление заказа отменено. Товары не списаны со склада.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmOrder()
    {
        var cart = ReadCart();
        if (cart.Count == 0)
        {
            TempData["ErrorMessage"] = "Заказ пуст. Добавьте товары из каталога.";
            return RedirectToAction(nameof(Cart));
        }

        if (cart.Any(item => item.Quantity < 1))
        {
            TempData["ErrorMessage"] = "В заказе обнаружено некорректное количество товара. Проверьте позиции.";
            return RedirectToAction(nameof(Cart));
        }

        var stockItemIds = cart.Select(item => item.StockItemId).Distinct().ToList();
        var orderableStockItems = await _context.TStockItems
            .AsNoTracking()
            .Where(item => stockItemIds.Contains(item.FStockItemId))
            .Include(item => item.FStockItemProduct)
            .ToListAsync();
        if (orderableStockItems.Count != stockItemIds.Count ||
            orderableStockItems.Any(item => item.FStockItemProduct.FProductCast <= 0))
        {
            TempData["ErrorMessage"] = "Один из товаров больше нельзя заказать. Удалите его из корзины и обновите заказ.";
            return RedirectToAction(nameof(Cart));
        }

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Challenge();

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var order = new TOrder
        {
            FUserId = userId,
            FOrderDate = DateTime.Today
        };
        _context.TOrders.Add(order);
        await _context.SaveChangesAsync();

        foreach (var line in cart)
        {
            // The conditional update prevents two concurrent orders from overselling the same size.
            var updatedRows = await _context.TStockItems
                .Where(item => item.FStockItemId == line.StockItemId &&
                               item.FStockItemCount >= line.Quantity)
                .ExecuteUpdateAsync(update => update.SetProperty(
                    item => item.FStockItemCount,
                    item => item.FStockItemCount - line.Quantity));

            if (updatedRows != 1)
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = "Недостаточно товара выбранного размера. Остатки обновлены — проверьте корзину.";
                return RedirectToAction(nameof(Cart));
            }

            _context.TOrderCompounds.Add(new TOrderCompound
            {
                FOrderId = order.FOrderId,
                FStockItemId = line.StockItemId,
                FStockItemCount = line.Quantity
            });
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        SaveCart([]);
        TempData["SuccessMessage"] = $"Заказ №{order.FOrderId} успешно оформлен.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<HashSet<int>> GetDiscountedProductIdsAsync()
    {
        var previousMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);

        var productIds = await _context.TOrderCompounds
            .AsNoTracking()
            .Where(item => item.FOrder.FOrderDate.Year == previousMonth.Year &&
                           item.FOrder.FOrderDate.Month == previousMonth.Month)
            .Select(item => item.FStockItem.FStockItemProductId)
            .Distinct()
            .ToListAsync();

        return productIds.Count == 0
            ? (await _context.TProducts.AsNoTracking().Select(product => product.FProductId).ToListAsync()).ToHashSet()
            : (await _context.TProducts.AsNoTracking()
                .Where(product => !productIds.Contains(product.FProductId))
                .Select(product => product.FProductId)
                .ToListAsync()).ToHashSet();
    }

    private ProductComponent BuildProductComponent(TProduct product, HashSet<int> discountedProductIds)
    {
        var originalPrice = product.FProductCast > 0 ? product.FProductCast : (decimal?)null;
        var hasDiscount = originalPrice.HasValue && discountedProductIds.Contains(product.FProductId);

        return new ProductComponent
        {
            ProductId = product.FProductId,
            ProductTitle = product.FProductTitle,
            ProductFabricator = product.FFabricator.FFabricatorTitle,
            ProductDescription = product.FProductDescription,
            ProductCompound = product.FProductCompound,
            ProductCategory = product.FCategory.FCategoryTitle,
            ProductSubCategory = product.FSubCategoryNavigation.FSubCategoryTitle,
            OriginalPrice = originalPrice,
            ProductPrice = originalPrice.HasValue
                ? hasDiscount ? decimal.Round(originalPrice.Value * 0.75m, 2) : originalPrice
                : null,
            HasDiscount = hasDiscount,
            ProductStockCount = product.TStockItems.Sum(item => item.FStockItemCount),
            ProductImageUrl = GetProductImageUrl(product.FProductImage)
        };
    }

    private string GetProductImageUrl(string? storedPath)
    {
        const string fallback = "/images/picture-placeholder.svg";
        var fileName = (storedPath ?? string.Empty)
            .Replace('\\', '/')
            .Split('/', StringSplitOptions.RemoveEmptyEntries)
            .LastOrDefault();

        if (string.IsNullOrWhiteSpace(fileName))
            return fallback;

        var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        return System.IO.File.Exists(Path.Combine(webRoot, "images", fileName))
            ? $"/images/{Uri.EscapeDataString(fileName)}"
            : fallback;
    }

    private List<CartLine> ReadCart()
    {
        var json = HttpContext.Session.GetString(CartSessionKey);
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            return JsonSerializer.Deserialize<List<CartLine>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private void SaveCart(List<CartLine> cart)
    {
        if (cart.Count == 0)
            HttpContext.Session.Remove(CartSessionKey);
        else
            HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }
}
