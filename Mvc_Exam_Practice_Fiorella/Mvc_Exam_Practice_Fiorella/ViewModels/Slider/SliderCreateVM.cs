using System.ComponentModel.DataAnnotations;

namespace Mvc_All.ViewModels.Slider
{
    public class SliderCreateVM
    {
        [Required]
        public IFormFile Image { get; set; }
    }
}
