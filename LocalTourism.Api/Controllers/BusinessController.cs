using LocalTourism.Application.DTOs.Business;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessController : ControllerBase
    {
        private readonly IBusinessRepository _businessRepo;

        public BusinessController(IBusinessRepository businessRepo)
        {
            _businessRepo = businessRepo;
        }

        // 1. Lấy danh sách doanh nghiệp đang chờ duyệt (Status = 0)
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            try
            {
                var users = await _businessRepo.GetPendingBusinessesAsync();

                var result = users.Select(b => new BusinessDTO
                {
                    Id = b.Id,
                    UserId = b.Id,
                    Name = b.BusinessProfile?.BusinessName ?? "N/A",
                    Email = b.Email,
                    Phone = b.Phone,
                    Address = b.BusinessProfile?.Address ?? "N/A", 
                    TaxCode = b.BusinessProfile?.TaxCode ?? "N/A",
                    TaxCodeImage = b.BusinessProfile?.TaxCodeImage ?? "",
                    OwnerID = b.BusinessProfile?.OwnerID ?? "",
                    Status = b.Status,
                    CreatedAt = b.CreatedAt,
                    BusinessAvatar = b.BusinessProfile?.BusinessAvatar,
                    Description = b.BusinessProfile?.Description
                }).ToList();

                return Ok(new { data = result });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi lấy danh sách chờ duyệt", error = ex.Message });
            }
        }

        // 2. Lấy danh sách doanh nghiệp đang hoạt động (Status = 1)
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            try
            {
                var users = await _businessRepo.GetActiveBusinessesAsync();

                var result = users.Select(b => new BusinessDTO
                {
                    Id = b.Id,
                    UserId = b.Id,
                    Name = b.BusinessProfile?.BusinessName ?? "N/A",
                    Email = b.Email,
                    Phone = b.Phone,
                    Address = b.BusinessProfile?.Address ?? "N/A", 
                    TaxCode = b.BusinessProfile?.TaxCode ?? "N/A",
                    Status = b.Status,
                    BusinessAvatar = b.BusinessProfile?.BusinessAvatar,
                    Description = b.BusinessProfile?.Description
                }).ToList();

                return Ok(new { data = result });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi lấy danh sách hoạt động", error = ex.Message });
            }
        }

        // 3. Duyệt doanh nghiệp
        [HttpPut("approve/{id}")]
        public async Task<IActionResult> Approve(int id)
        {
            var success = await _businessRepo.ApproveBusinessAsync(id);
            if (!success)
                return NotFound(new { message = "Không tìm thấy doanh nghiệp hoặc duyệt thất bại" });

            return Ok(new { message = "Đã duyệt doanh nghiệp thành công!" });
        }

        // 4. Từ chối doanh nghiệp
        [HttpPut("reject/{id}")]
        public async Task<IActionResult> Reject(int id)
        {
            var success = await _businessRepo.RejectBusinessAsync(id);
            if (!success)
                return NotFound(new { message = "Không tìm thấy doanh nghiệp hoặc thao tác thất bại" });

            return Ok(new { message = "Đã từ chối hồ sơ doanh nghiệp này." });
        }

        // 5. Toggle nhanh
        [HttpPatch("active-toggle/{id}")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var success = await _businessRepo.ApproveBusinessAsync(id);
            if (!success) return NotFound();

            return Ok(new { message = "Cập nhật trạng thái thành công" });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDetail(int id)
        {
            // Gọi thông qua Repository
            var business = await _businessRepo.GetBusinessDetailAsync(id);

            if (business == null)
                return NotFound(new { message = "Không tìm thấy thông tin doanh nghiệp" });

            // Map dữ liệu sang DTO để trả về cho React
            var result = new BusinessDTO
            {
                Id = business.Id,
                UserId = business.Id,
                Name = business.BusinessProfile?.BusinessName ?? "N/A",
                Email = business.Email,
                Phone = business.Phone,
                Address = business.BusinessProfile?.Address ?? "N/A",
                TaxCode = business.BusinessProfile?.TaxCode ?? "N/A",
                TaxCodeImage = business.BusinessProfile?.TaxCodeImage ?? "",
                OwnerID = business.BusinessProfile?.OwnerID ?? "",
                Status = business.Status,
                CreatedAt = business.CreatedAt,
                BusinessAvatar = business.BusinessProfile?.BusinessAvatar,
                Description = business.BusinessProfile?.Description
            };

            return Ok(new { data = result });
        }
        [HttpGet("profile/user/{userId}")]
        public async Task<IActionResult> GetProfileByUserId(int userId)
        {
            try
            {
                var business = await _businessRepo.GetBusinessDetailAsync(userId);

                if (business == null || business.BusinessProfile == null)
                    return NotFound(new { message = "Không tìm thấy hồ sơ doanh nghiệp cho người dùng này" });

                return Ok(new
                {
                    id = business.BusinessProfile.Id, 
                    businessName = business.BusinessProfile.BusinessName,
                    userId = business.Id 
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi hệ thống", error = ex.Message });
            }
        }
        // lay ds bị từ chối
        [HttpGet("rejected")]
        public async Task<IActionResult> GetRejectedBusinesses()
        {
            var result = await _businessRepo.GetRejectedBusinessesAsync();

            return Ok(new
            {
                success = true,
                message = "Lấy danh sách doanh nghiệp bị từ chối thành công",
                data = result
            });
        }
        [HttpPatch("soft-delete/{id}")]
        public async Task<IActionResult> SoftDeleteBusiness(int id)
        {
            var success = await _businessRepo.SoftDeleteBusinessAsync(id);


            if (!success)
                return NotFound(new { message = "Không tìm thấy doanh nghiệp hoặc xóa mềm thất bại" });

            return Ok(new { message = "Đã xóa mềm doanh nghiệp thành công" });
        }
        [HttpGet("locked")]
        public async Task<IActionResult> GetLockedBusinesses()
        {
            var users = await _businessRepo.GetLockedBusinessesAsync();

            var result = users.Select(b => new BusinessDTO
            {
                Id = b.Id,
                UserId = b.Id,
                Name = b.BusinessProfile?.BusinessName ?? "N/A",
                Email = b.Email,
                Phone = b.Phone,
                Address = b.BusinessProfile?.Address ?? "N/A",
                TaxCode = b.BusinessProfile?.TaxCode ?? "N/A",
                TaxCodeImage = b.BusinessProfile?.TaxCodeImage ?? "",
                OwnerID = b.BusinessProfile?.OwnerID ?? "",
                Status = b.Status,
                CreatedAt = b.CreatedAt,
                BusinessAvatar = b.BusinessProfile?.BusinessAvatar,
                Description = b.BusinessProfile?.Description
            }).ToList();

            return Ok(new { data = result });
        }


        [HttpPatch("restore/{id}")]
        public async Task<IActionResult> RestoreBusiness(int id)
        {
            var success = await _businessRepo.RestoreBusinessAsync(id);

            if (!success)
                return NotFound(new { message = "Không tìm thấy doanh nghiệp" });

            return Ok(new { message = "Đã mở khóa doanh nghiệp" });
        }
    }
}