using Microsoft.AspNetCore.Mvc;

namespace WebAppmvc1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
