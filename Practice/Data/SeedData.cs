using Practice.Models;
using Microsoft.EntityFrameworkCore;

namespace Practice.Data;

public static class SeedData
{
    /// <summary>
    /// Создаёт справочники и несколько товаров, связанных с ними через навигационные свойства.
    /// Id не задаются: их выставит база (AUTOINCREMENT) при сохранении.
    /// </summary>
    public static List<TProduct> CreateProducts()
    {
        // Категории
        var shoes = new TCategory { FCategoryTitle = "Обувь" };
        var accessories = new TCategory { FCategoryTitle = "Аксессуары" };

        // Производители
        var nike = new TFabricator { FFabricatorTitle = "Nike" };
        var adidas = new TFabricator { FFabricatorTitle = "Adidas" };
        var puma = new TFabricator { FFabricatorTitle = "Puma" };

        // Подкатегории
        var sneakers = new TSubCategory { FSubCategoryTitle = "Кроссовки" };
        var boots = new TSubCategory { FSubCategoryTitle = "Ботинки" };
        var socks = new TSubCategory { FSubCategoryTitle = "Носки" };

        // Товары
        return new List<TProduct>
        {
            new TProduct
            {
                FProductTitle = "Nike Air Max 90",
                FProductDescription = "Классические кроссовки с воздушной подушкой в подошве",
                FProductCompound = "Кожа, текстиль, резина",
                FProductCast = 12990m,
                FProductImage = "images/nike-air-max-90.jpg",
                FCategory = shoes,
                FFabricator = nike,
                FSubCategoryNavigation = sneakers
            },
            new TProduct
            {
                FProductTitle = "Adidas Ultraboost 22",
                FProductDescription = "Беговые кроссовки с амортизацией Boost",
                FProductCompound = "Primeknit, термопластичный полиуретан",
                FProductCast = 15490m,
                FProductImage = "images/adidas-ultraboost-22.jpg",
                FCategory = shoes,
                FFabricator = adidas,
                FSubCategoryNavigation = sneakers
            },
            new TProduct
            {
                FProductTitle = "Puma Suede Classic",
                FProductDescription = "Повседневные кеды из замши",
                FProductCompound = "Замша, резина",
                FProductCast = 8990m,
                FProductImage = "images/puma-suede-classic.jpg",
                FCategory = shoes,
                FFabricator = puma,
                FSubCategoryNavigation = sneakers
            },
            new TProduct
            {
                FProductTitle = "Adidas Terrex Winter Boot",
                FProductDescription = "Утеплённые ботинки для холодной погоды",
                FProductCompound = "Натуральная кожа, мембрана, шерсть",
                FProductCast = 17990m,
                FProductImage = "images/adidas-terrex-winter-boot.jpg",
                FCategory = shoes,
                FFabricator = adidas,
                FSubCategoryNavigation = boots
            },
            new TProduct
            {
                FProductTitle = "Nike Everyday Cushioned",
                FProductDescription = "Спортивные носки с усиленной стопой",
                FProductCompound = "Хлопок 70%, полиэстер 28%, эластан 2%",
                FProductCast = 1490m,
                FProductImage = "images/nike-everyday-socks.jpg",
                FCategory = accessories,
                FFabricator = nike,
                FSubCategoryNavigation = socks
            }
        };
    }

    /// <summary>
    /// Записывает товары в базу, если таблица товаров пустая.
    /// Связанные категории, производители и подкатегории EF Core вставит сам.
    /// </summary>  
    public static void Seed(IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShoesContext>();

        db.Database.ExecuteSqlRaw(
            "CREATE UNIQUE INDEX IF NOT EXISTS UX_T_User_FLogin ON T_User (f_Login COLLATE NOCASE)");

        if (db.TProducts.Any())
            return;

        db.TProducts.AddRange(CreateProducts());
        db.SaveChanges();
    }
}
