using Microsoft.AspNetCore.Mvc;

namespace SecureAuthApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Login", "Auth");
            return View();
        }
    }
}
