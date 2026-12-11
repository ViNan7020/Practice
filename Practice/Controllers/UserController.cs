using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practice.Data;
using Practice.Models;
using Practice.Models.FormModels;

namespace Practice.Controllers;

public sealed class UserController : Controller
{
    private const int AuthorizedUserRoleId = 3;
    private readonly ShoesContext _dbContext;

    public UserController(ShoesContext shoesContext)
    {
        _dbContext = shoesContext;
    }

    [HttpGet]
    public IActionResult Index(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Catalog");

        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(LoginViewModel model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid)
            return View(model);

        var login = model.Login.Trim().ToLowerInvariant();
        var user = await _dbContext.TUsers
            .AsNoTracking()
            .Include(item => item.FRole)
            .FirstOrDefaultAsync(item => EF.Functions.Collate(item.FLogin, "NOCASE") == login);

        if (user is null)
        {
            ModelState.AddModelError(nameof(model.Login),
                "Пользователь с таким логином не найден. Проверьте логин или зарегистрируйтесь.");
            return View(model);
        }

        await SignInUserAsync(user);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Index", "Catalog");
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Catalog");

        return View(new RegistrationViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegistrationViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Catalog");

        if (!ModelState.IsValid)
            return View(model);

        var login = model.Login.Trim().ToLowerInvariant();
        var loginExists = await _dbContext.TUsers
            .AnyAsync(user => EF.Functions.Collate(user.FLogin, "NOCASE") == login);

        if (loginExists)
        {
            ModelState.AddModelError(nameof(model.Login), "Этот логин уже занят. Выберите другой.");
            return View(model);
        }

        var role = await _dbContext.TRoles
            .FirstOrDefaultAsync(item => item.FRoleId == AuthorizedUserRoleId);

        if (role is null)
        {
            ModelState.AddModelError(string.Empty, "Не удалось определить роль нового пользователя. Обратитесь к администратору.");
            return View(model);
        }

        var user = new TUser
        {
            FLogin = login,
            FFirstName = model.FirstName.Trim(),
            FSecondName = model.SecondName.Trim(),
            FLastName = string.IsNullOrWhiteSpace(model.LastName) ? null : model.LastName.Trim(),
            FRoleId = role.FRoleId,
            FRole = role
        };

        _dbContext.TUsers.Add(user);
        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(model.Login), "Не удалось сохранить пользователя. Возможно, этот логин уже занят.");
            return View(model);
        }

        await SignInUserAsync(user);
        TempData["SuccessMessage"] = "Регистрация завершена. Вы вошли в систему.";
        return RedirectToAction("Index", "Catalog");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Index));
    }

    private Task SignInUserAsync(TUser user)
    {
        var fullName = string.Join(" ", new[]
        {
            user.FSecondName,
            user.FFirstName,
            user.FLastName
        }.Where(value => !string.IsNullOrWhiteSpace(value)));

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.FUserId.ToString()),
            new(ClaimTypes.Name, fullName),
            new(ClaimTypes.Role, user.FRole.FRoleTitle),
            new("Login", user.FLogin)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }
}
