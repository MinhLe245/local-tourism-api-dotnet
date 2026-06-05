using Microsoft.AspNetCore.Http;

namespace Application.Interfaces
{
    public interface ICloudinaryService
    {
        Task<string?> UploadImageAsync(IFormFile file);
       // Task<List<string>> UploadMultipleImagesAsync(List<IFormFile> files);
        Task<string?> UploadVideoAsync(IFormFile file);
    }
}