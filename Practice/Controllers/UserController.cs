using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Practice.Data;
using Practice.Models;
using Practice.Models.FormModels;
using System.Diagnostics;

namespace Practice.Controllers
{
    public class UserController : Controller
    {
        ShoesContext dbContext;
        public UserController(ShoesContext shoesContext)
        {
            dbContext = shoesContext;
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(UserFormModel model)
        {
            if (dbContext.TUsers.FirstOrDefault(x => x.FLogin == model.Login) != null)
            {
                return RedirectToAction("Register");
            }

            TUser user = new TUser()
            {
                FFirstName = model.FirstName,
                FLastName = model.LastName,
                FLogin = model.Login,
                FSecondName = model.SecondName,
                FRoleId = 3,
            };
            dbContext.Add(user);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
