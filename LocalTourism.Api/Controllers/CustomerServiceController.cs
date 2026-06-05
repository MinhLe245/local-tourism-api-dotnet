using Microsoft.AspNetCore.Mvc;
using LocalTourism.Domain.Interfaces;

namespace LocalTourism.Api.Controllers
{
    [Route("api/customer/[controller]")]
    [ApiController]
    public class CustomerServiceController : ControllerBase
    {
        private readonly ICustomerServiceRepository _customerRepo;

        public CustomerServiceController(ICustomerServiceRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        // Lấy dịch vụ lưu trú
        [HttpGet("accommodation")]
        public async Task<IActionResult> GetAccommodationServices(
            [FromQuery] string? location,
            [FromQuery] string? search)
        {
            try
            {
                var services = await _customerRepo.GetAllAccommodationServicesAsync();

                if (!string.IsNullOrWhiteSpace(location))
                {
                    var key = NormalizeKeyword(location);

                    services = services.Where(s =>
                        NormalizeKeyword(s.Address ?? "").Contains(key) ||
                        NormalizeKeyword(s.BusinessProfile?.Address ?? "").Contains(key)
                    );
                }

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var key = NormalizeKeyword(search);

                    services = services.Where(s =>
                        NormalizeKeyword(s.Name ?? "").Contains(key) ||
                        NormalizeKeyword(s.Address ?? "").Contains(key) ||
                        NormalizeKeyword(s.Description ?? "").Contains(key) ||
                        NormalizeKeyword(s.ServiceCategory?.CategoryName ?? "").Contains(key)
                    );
                }

                var data = services.Select(MapServiceListItem).ToList();

                return Ok(new
                {
                    success = true,
                    message = "Lấy danh sách dịch vụ lưu trú thành công",
                    count = data.Count,
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server: " + ex.Message
                });
            }
        }

        // Lấy dịch vụ thông tin
        [HttpGet("information")]
        public async Task<IActionResult> GetInformationServices(
            [FromQuery] string? location,
            [FromQuery] string? search)
        {
            try
            {
                var services = await _customerRepo.GetAllInformationServicesAsync();

                if (!string.IsNullOrWhiteSpace(location))
                {
                    var key = NormalizeKeyword(location);

                    services = services.Where(s =>
                        NormalizeKeyword(s.Address ?? "").Contains(key) ||
                        NormalizeKeyword(s.BusinessProfile?.Address ?? "").Contains(key)
                    );
                }

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var key = NormalizeKeyword(search);

                    services = services.Where(s =>
                        NormalizeKeyword(s.Name ?? "").Contains(key) ||
                        NormalizeKeyword(s.Address ?? "").Contains(key) ||
                        NormalizeKeyword(s.Description ?? "").Contains(key) ||
                        NormalizeKeyword(s.ServiceCategory?.CategoryName ?? "").Contains(key)
                    );
                }

                var data = services.Select(MapServiceListItem).ToList();

                return Ok(new
                {
                    success = true,
                    message = "Lấy danh sách dịch vụ thông tin thành công",
                    count = data.Count,
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server: " + ex.Message
                });
            }
        }

        // Lấy tất cả dịch vụ có lọc theo loại, địa điểm, tìm kiếm
        [HttpGet]
        public async Task<IActionResult> GetAllServices(
            [FromQuery] string? type,
            [FromQuery] string? location,
            [FromQuery] string? search)
        {
            try
            {
                var services = await _customerRepo.GetAllServicesAsync(type, location, search);

                var data = services.Select(MapServiceListItem).ToList();

                return Ok(new
                {
                    success = true,
                    message = "Lấy danh sách dịch vụ thành công",
                    count = data.Count,
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server: " + ex.Message
                });
            }
        }

        // Chi tiết dịch vụ
        [HttpGet("{id}")]
        public async Task<IActionResult> GetServiceDetail(int id)
        {
            try
            {
                var service = await _customerRepo.GetServiceDetailAsync(id);

                if (service == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Dịch vụ không tồn tại."
                    });
                }

                var images = string.IsNullOrWhiteSpace(service.Image)
                    ? new List<string>()
                    : service.Image.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .ToList();

                var result = new
                {
                    id = service.Id,
                    businessId = service.BusinessId,
                    businessName = service.BusinessProfile?.BusinessName ?? "N/A",
                    name = service.Name ?? "",
                    address = service.Address ?? "",
                    categoryId = service.ServiceCategoryId,
                    categoryName = service.ServiceCategory?.CategoryName ?? "Chưa có loại",
                    videoUrl = service.VideoUrl,
                    image = service.Image ?? "",
                    images,
                    description = service.Description ?? "",
                    status = service.Status == 1,
                    paymentMethod = service.PaymentMethod,
                    averageRating = 5.0,

                    lowestPrice = service.ServiceOptions != null && service.ServiceOptions.Any()
                        ? (double)service.ServiceOptions.Min(o => o.Price)
                        : 0.0,

                    serviceOptions = service.ServiceOptions?.Select(o => new
                    {
                        id = o.Id,
                        name = o.Name,
                        maxAudult = o.MaxAudult,
                        totalInventory = o.TotalInventory,
                        availableInventory = o.AvailableInventory,
                        price = o.Price,
                        description = o.Description,
                        discountPercent = o.DiscountPercent,
                        discountStart = o.Discountstart?.ToString("yyyy-MM-ddTHH:mm:ss"),
                        discountEnd = o.Discountend?.ToString("yyyy-MM-ddTHH:mm:ss")
                    }).ToList(),

                    businessProfile = service.BusinessProfile == null ? null : new
                    {
                        id = service.BusinessProfile.Id,
                        businessName = service.BusinessProfile.BusinessName,
                        address = service.BusinessProfile.Address,
                        taxCode = service.BusinessProfile.TaxCode,
                        businessAvatar = service.BusinessProfile.BusinessAvatar,
                        description = service.BusinessProfile.Description
                    }
                };

                return Ok(new
                {
                    success = true,
                    message = "Lấy thông tin chi tiết thành công",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server: " + ex.Message
                });
            }
        }

        private static object MapServiceListItem(LocalTourism.Domain.Entities.Service s)
        {
            var images = string.IsNullOrWhiteSpace(s.Image)
                ? new List<string>()
                : s.Image.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

            return new
            {
                id = s.Id,
                name = s.Name ?? "Không tên",
                address = s.Address ?? "Địa chỉ đang cập nhật",
                categoryId = s.ServiceCategoryId,
                categoryName = s.ServiceCategory?.CategoryName ?? "Chưa phân loại",
                businessName = s.BusinessProfile?.BusinessName ?? "N/A",
                image = s.Image ?? "",
                images,
                description = s.Description ?? "",
                status = s.Status,
                lowestPrice = s.ServiceOptions != null && s.ServiceOptions.Any()
                    ? (double)s.ServiceOptions.Min(o => o.Price)
                    : 0.0
            };
        }

        private static string NormalizeKeyword(string input)
        {
            return input
                .ToLower()
                .Trim()
                .Replace("tp. ", "")
                .Replace("tp ", "")
                .Replace("thành phố ", "")
                .Replace("tỉnh ", "")
                .Replace("đ", "d")
                .Replace("á", "a")
                .Replace("à", "a")
                .Replace("ả", "a")
                .Replace("ã", "a")
                .Replace("ạ", "a")
                .Replace("ă", "a")
                .Replace("ắ", "a")
                .Replace("ằ", "a")
                .Replace("ẳ", "a")
                .Replace("ẵ", "a")
                .Replace("ặ", "a")
                .Replace("â", "a")
                .Replace("ấ", "a")
                .Replace("ầ", "a")
                .Replace("ẩ", "a")
                .Replace("ẫ", "a")
                .Replace("ậ", "a")
                .Replace("é", "e")
                .Replace("è", "e")
                .Replace("ẻ", "e")
                .Replace("ẽ", "e")
                .Replace("ẹ", "e")
                .Replace("ê", "e")
                .Replace("ế", "e")
                .Replace("ề", "e")
                .Replace("ể", "e")
                .Replace("ễ", "e")
                .Replace("ệ", "e")
                .Replace("í", "i")
                .Replace("ì", "i")
                .Replace("ỉ", "i")
                .Replace("ĩ", "i")
                .Replace("ị", "i")
                .Replace("ó", "o")
                .Replace("ò", "o")
                .Replace("ỏ", "o")
                .Replace("õ", "o")
                .Replace("ọ", "o")
                .Replace("ô", "o")
                .Replace("ố", "o")
                .Replace("ồ", "o")
                .Replace("ổ", "o")
                .Replace("ỗ", "o")
                .Replace("ộ", "o")
                .Replace("ơ", "o")
                .Replace("ớ", "o")
                .Replace("ờ", "o")
                .Replace("ở", "o")
                .Replace("ỡ", "o")
                .Replace("ợ", "o")
                .Replace("ú", "u")
                .Replace("ù", "u")
                .Replace("ủ", "u")
                .Replace("ũ", "u")
                .Replace("ụ", "u")
                .Replace("ư", "u")
                .Replace("ứ", "u")
                .Replace("ừ", "u")
                .Replace("ử", "u")
                .Replace("ữ", "u")
                .Replace("ự", "u")
                .Replace("ý", "y")
                .Replace("ỳ", "y")
                .Replace("ỷ", "y")
                .Replace("ỹ", "y")
                .Replace("ỵ", "y");
        }
    }
}