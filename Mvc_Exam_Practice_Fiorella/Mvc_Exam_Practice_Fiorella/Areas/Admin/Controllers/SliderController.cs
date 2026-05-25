using Microsoft.AspNetCore.Mvc;
using Mvc_All.Services.Interfaces;
using Mvc_All.ViewModels.Slider;
using Mvc_Exam_Practice_Fiorella.ViewModels.Slider;

namespace Mvc_All.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly ISliderService _sliderService;
        public SliderController(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }
        public async Task<IActionResult> Index()
        {
            var sliders = await _sliderService.GetAllAdminAsync();
            return View(sliders);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(SliderCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            await _sliderService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            var slider = await _sliderService.GetByIdAsync(id.Value);
            if (slider == null) return NotFound();
            return View(slider);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return BadRequest();
            await _sliderService.DeleteAsync(id.Value);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return BadRequest();
            var slider = await _sliderService.GetByIdAsync(id.Value);
            if (slider == null) return NotFound();
            return View(new SliderUpdateVM
            {
                Image = slider.Image
            });
        }

        [HttpPost]

        public async Task<IActionResult> Update(int? id, SliderUpdateVM model)
        {
            if (id is null) return BadRequest();
            var slider = await _sliderService.GetByIdAsync(id.Value);
            if(slider == null) return NotFound();
            if (!ModelState.IsValid) return View(model);
            await _sliderService.UpdateAsync(id.Value, model);
            return RedirectToAction(nameof(Index));
        }
    }
}
