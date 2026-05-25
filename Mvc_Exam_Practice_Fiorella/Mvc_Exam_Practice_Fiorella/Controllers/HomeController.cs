using Microsoft.AspNetCore.Mvc;

namespace Mvc_All.Controllers
{
    public class HomeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            return View();
        }

    }
}
