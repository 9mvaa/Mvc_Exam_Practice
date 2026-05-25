using Microsoft.AspNetCore.Mvc;
using Mvc_All.Services.Interfaces;

namespace Mvc_All.ViewComponents
{
    public class ProductsViewComponent : ViewComponent
    {
        private readonly ICategoryService _categoryService;
        public ProductsViewComponent(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _categoryService.GetAllAsync();
            return View(categories);
        }
    }
}
