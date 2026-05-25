using Microsoft.EntityFrameworkCore;
using Mvc_All.Data;
using Mvc_All.Models;
using Mvc_All.Services.Interfaces;
using Mvc_All.ViewModels.Category;

namespace Mvc_All.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CategoryCreateVM category)
        {
            await _context.Categories.AddAsync(new Category 
            { 
                Name = category.Name 
            });
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _context.Categories.FirstOrDefaultAsync(m=>m.Id == id);

            _context.Remove(data);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CategoryVM>> GetAllAdminAsync()
        {
            var categories = await _context.Categories.Include(p=>p.Products)
                .Select(c => new CategoryVM
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync();
            return categories;
        }

        public async Task<IEnumerable<CategoryUIVM>> GetAllAsync()
        {
            var categories = await _context.Categories.Include(p => p.Products)
                                                      .Select(c => new CategoryUIVM
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync();
            return categories;
        }

        public async Task<CategoryDetailVM> GetByIdAsync(int id)
        {
            var data = await _context.Categories.FirstOrDefaultAsync(m => m.Id == id);
            return new CategoryDetailVM
            {
                Id = data.Id,
                Name = data.Name
            };
        }

        public async Task<bool> IsExistAsync(string name)
        {
            return await _context.Categories.AnyAsync(c => c.Name.Trim() == name.Trim());
        }
            
        public async Task<bool> IsExistExceptByIdAsync(string name, int id)
        {
            return await _context.Categories.AnyAsync(c => c.Name.Trim() == name.Trim() && c.Id != id);
        }
        

        public async Task UpdateAsync(int id, CategoryUpdateVM model)
        {
            var data = await _context.Categories.FirstOrDefaultAsync(m => m.Id == id);
            data.Name = model.Name;
            await _context.SaveChangesAsync();
        }
    }
}
