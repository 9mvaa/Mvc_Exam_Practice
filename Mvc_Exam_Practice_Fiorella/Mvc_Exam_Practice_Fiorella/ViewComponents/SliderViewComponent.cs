using Microsoft.AspNetCore.Mvc;
using Mvc_All.Models;
using Mvc_All.Services.Interfaces;

namespace Mvc_All.ViewComponents
{
    public class SliderViewComponent : ViewComponent
    {
        private readonly ISliderInfoService _sliderInfoService;
        private readonly ISliderService _sliderService;

        public SliderViewComponent(ISliderInfoService sliderInfoService,
                                   ISliderService sliderService)
        {
            _sliderInfoService = sliderInfoService;
            _sliderService = sliderService;
        }   
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sliders = await _sliderService.GetAllAsync();
            var sliderInfo = await _sliderInfoService.GetAsync();
            SliderVMVC model = new()
                {
                    Sliders = sliders,
                    SliderInfo = sliderInfo
                };  
            return View(model);
        }
    }

    public class SliderVMVC
    {
        public IEnumerable<Slider> Sliders { get; set; }
        public SliderInfo SliderInfo { get; set; }
    }
}
