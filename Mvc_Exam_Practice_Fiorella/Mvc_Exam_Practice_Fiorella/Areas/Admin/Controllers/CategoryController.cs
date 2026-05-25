using Microsoft.AspNetCore.Mvc;
using Mvc_All.Models;
using Mvc_All.Services.Interfaces;
using Mvc_All.ViewModels.Category;

namespace Mvc_All.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAdminAsync();
            return View(categories);
        }

        [HttpGet]

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CategoryCreateVM model)
        {
            if (!ModelState.IsValid) return View(model);
            var exist = await _categoryService.IsExistAsync(model.Name);
            if(exist)
            {
                ModelState.AddModelError("Name", "This category already exists");
                return View(model);
            }
            await _categoryService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if(id is null) return BadRequest();
            await _categoryService.DeleteAsync((int)id);
            return RedirectToAction(nameof(Index)); 
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            var data = await _categoryService.GetByIdAsync((int)id);
            if (data is null) return NotFound();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return BadRequest();
            var data = await _categoryService.GetByIdAsync((int)id);
            if (data is null) return NotFound();
            return View(new CategoryUpdateVM { Name = data.Name });
        }

        [HttpPost]

        public async Task<IActionResult> Update(int? id, CategoryUpdateVM model)
        {
            if (!ModelState.IsValid) return View(model);
            if (id is null) return BadRequest();
            var data = await _categoryService.GetByIdAsync((int)id);
            if (data is null) return NotFound();
            var exist = await _categoryService.IsExistExceptByIdAsync(model.Name, data.Id);
            if (exist)
            {
                ModelState.AddModelError("Name", "This category already exists");
                return View(model);
            }
            await _categoryService.UpdateAsync((int)id, model); 
            return RedirectToAction(nameof(Index));

        }

    }
}
