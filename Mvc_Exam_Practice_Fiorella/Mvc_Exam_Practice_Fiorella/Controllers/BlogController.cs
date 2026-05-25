using Microsoft.AspNetCore.Mvc;
using Mvc_All.Services.Interfaces;

namespace Mvc_All.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogService _blogService;
        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }
        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(int id)
        {
            var blog = await _blogService.GetById(id);
            return View(blog);
        }
    }
}