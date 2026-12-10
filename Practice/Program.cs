using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Practice;
using Practice.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ShoesContext>();
builder.Services.AddScoped<IFootRepository, FootRepository>();
builder.Services.AddValidation();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "CatalogMain",
    pattern: "{controller=Catalog}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "RegisterPage",
    pattern: "{controller=User}/{action=Register}/{id?}");

app.MapControllerRoute(
    name: "RegisterPage",
    pattern: "{controller=User}/{action=Index}/{id?}");

SeedData.Seed(app);
app.Run();
