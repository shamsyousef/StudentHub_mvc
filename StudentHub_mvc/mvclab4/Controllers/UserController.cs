using Microsoft.AspNetCore.Mvc;
using mvclab4.Models;

namespace mvclab4.Controllers
{
    public class UserController : Controller
    {
        MyContext db = new MyContext();
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Login"); 
            }
            return View(user);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View("~/Views/User/Login.cshtml");
        }


        [HttpPost]
        public IActionResult Login(User model)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == model.Email && u.Password == model.Password);

            if (user == null)
            {
              
                ModelState.AddModelError(string.Empty, "Invalid Email or Password");
                return View(model);
            }
            HttpContext.Session.SetString("UserName", user.Email);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
