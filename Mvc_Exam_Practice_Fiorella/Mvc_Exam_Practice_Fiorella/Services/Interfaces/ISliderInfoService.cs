using Mvc_All.Models;

namespace Mvc_All.Services.Interfaces
{
    public interface ISliderInfoService
    {
        Task<SliderInfo> GetAsync();
    }
}
