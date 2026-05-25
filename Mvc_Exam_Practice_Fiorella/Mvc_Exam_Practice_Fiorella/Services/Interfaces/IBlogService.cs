using Mvc_All.Models;

namespace Mvc_All.Services.Interfaces
{
    public interface IBlogService
    {
        Task<IEnumerable<Blog>> GetAllAsync();
        Task<Blog> GetById(int id);
    }
}
