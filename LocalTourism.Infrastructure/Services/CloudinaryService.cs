using Application.Interfaces;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using LocalTourism.Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(IOptions<CloudinarySettings> config)
        {
            var settings = config.Value;

            if (string.IsNullOrEmpty(settings.CloudName))
            {
                Console.WriteLine(" LỖI: CloudinarySettings KHÔNG ĐỌC ĐƯỢC DỮ LIỆU TỪ APPSETTINGS!");
            }
            else
            {
                Console.WriteLine($" ĐÃ NẠP CLOUDINARY: {settings.CloudName}");
            }

            var acc = new Account(settings.CloudName, settings.ApiKey, settings.ApiSecret);
            _cloudinary = new Cloudinary(acc);
        }

        public async Task<string?> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "LocalTourism/Images"
            };

            var result = await _cloudinary.UploadAsync(uploadParams);

            // KIỂM TRA LỖI TRỰC TIẾP TỪ CLOUDINARY
            if (result.Error != null)
            {
                // Nó sẽ in dòng này ra màn hình Console màu đen của bạn
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("❌ LỖI CLOUDINARY: " + result.Error.Message);
                Console.WriteLine("------------------------------------------");

                // Thay vì return null, hãy quăng lỗi để Swagger báo đỏ luôn cho dễ nhìn
                throw new Exception("Cloudinary báo lỗi: " + result.Error.Message);
            }

            return result.SecureUrl?.ToString();
        }

        public async Task<string?> UploadVideoAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            try
            {
                using var stream = file.OpenReadStream();
                var uploadParams = new VideoUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = "LocalTourism/Videos",
                    // Xóa dòng ResourceType = "video" đi vì nó là Read-only
                    Transformation = new Transformation().Quality("auto").FetchFormat("auto")
                };

                var result = await _cloudinary.UploadAsync(uploadParams);

                if (result.Error != null)
                {
                    Console.WriteLine($">>> CLOUDINARY VIDEO ERROR: {result.Error.Message}");
                    return null;
                }

                return result.SecureUrl?.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($">>> VIDEO EXCEPTION: {ex.Message}");
                return null;
            }
        }
    }
}