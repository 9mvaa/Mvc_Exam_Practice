using Mvc_All.Models;
using Mvc_All.ViewModels.Category;

namespace Mvc_All.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryUIVM>> GetAllAsync();
        Task<IEnumerable<CategoryVM>> GetAllAdminAsync();
        Task CreateAsync(CategoryCreateVM category);    
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, CategoryUpdateVM model);
        Task<CategoryDetailVM> GetByIdAsync(int id);
        Task<bool> IsExistAsync(string name);
        Task<bool> IsExistExceptByIdAsync(string name, int id);
    }
}
