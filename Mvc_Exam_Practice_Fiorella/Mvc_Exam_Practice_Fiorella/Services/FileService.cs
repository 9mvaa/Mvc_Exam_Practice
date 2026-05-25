using Mvc_All.Services.Interfaces;

namespace Mvc_All.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void Delete(string path)
        {
            if(File.Exists(path))
            {
                File.Delete(path);
            }
        }

        public string GeneratePath(string folder, string fileName)
        {
            return Path.Combine(_env.WebRootPath, folder, fileName);
        }

        public string GenereateUniqueFileName(string fileName)
        {
            return Guid.NewGuid().ToString() + "_" + fileName;  
        }

        public async Task UploadAsync(IFormFile file, string path)
        {
            using FileStream stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
        }
    }
}
