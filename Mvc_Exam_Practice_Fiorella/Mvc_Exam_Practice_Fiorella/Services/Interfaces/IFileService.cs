namespace Mvc_All.Services.Interfaces
{
    public interface IFileService
    {
        string GenereateUniqueFileName(string fileName); 
        string GeneratePath(string folder, string fileName);
        Task UploadAsync(IFormFile file, string path);
        void Delete(string path);
    }
}
