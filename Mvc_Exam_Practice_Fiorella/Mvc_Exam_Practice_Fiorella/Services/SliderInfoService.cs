using Microsoft.EntityFrameworkCore;
using Mvc_All.Data;
using Mvc_All.Models;
using Mvc_All.Services.Interfaces;

namespace Mvc_All.Services
{
    public class SliderInfoService : ISliderInfoService
    {
        private readonly AppDbContext _context;
        public SliderInfoService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<SliderInfo> GetAsync()
        {
            return await _context.SliderInfos.FirstOrDefaultAsync();
        }
    }
}
