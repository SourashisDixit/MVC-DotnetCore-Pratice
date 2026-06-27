using Microsoft.AspNetCore.Mvc;

namespace First_MVC_Project.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }


        public IActionResult Registration()
        {
            return View();
        }
    }
}
