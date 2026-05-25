using Mvc_All.Models;
using Mvc_All.ViewModels.Slider;
using Mvc_Exam_Practice_Fiorella.ViewModels.Slider;

namespace Mvc_All.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IEnumerable<Slider>> GetAllAsync();
        Task<IEnumerable<SliderVM>> GetAllAdminAsync();
        Task CreateAsync(SliderCreateVM model);
        Task<SliderDetailVM> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, SliderUpdateVM model);
    }
}
