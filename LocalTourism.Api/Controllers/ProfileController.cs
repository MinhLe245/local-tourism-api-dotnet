using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Domain.DTOs.Profile;
using System.Security.Claims;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class ProfileController : ControllerBase
    {
        private readonly IProfileRepository _profileRepo;
        private readonly IUnitOfWork _unitOfWork;

        public ProfileController(IProfileRepository profileRepo, IUnitOfWork unitOfWork)
        {
            _profileRepo = profileRepo;
            _unitOfWork = unitOfWork;
        }

        // Lấy UserId từ JWT Claim
        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        [HttpGet("customer")]
        public async Task<IActionResult> GetCustomerProfile()
        {
            var result = await _profileRepo.GetCustomerProfileAsync(GetUserId());
            return result != null ? Ok(result) : NotFound("Không tìm thấy hồ sơ.");
        }

        [HttpGet("business")]
        public async Task<IActionResult> GetBusinessProfile()
        {
            var result = await _profileRepo.GetBusinessProfileAsync(GetUserId());
            return result != null ? Ok(result) : NotFound("Không tìm thấy hồ sơ doanh nghiệp.");
        }

        [HttpPut("customer/update")]
        public async Task<IActionResult> UpdateCustomer(CustomerUpdateDTO model)
        {
            var success = await _profileRepo.UpdateCustomerProfileAsync(GetUserId(), model);
            if (!success) return BadRequest("Cập nhật thất bại.");

            // Unit of Work thực hiện SaveChanges
            var result = await _unitOfWork.CompleteAsync();
            return result > 0 ? Ok("Cập nhật thành công.") : StatusCode(500, "Lỗi khi lưu dữ liệu.");
        }

        [HttpPut("business/update")]
        public async Task<IActionResult> UpdateBusiness(BusinessUpdateDTO model)
        {
            var success = await _profileRepo.UpdateBusinessProfileAsync(GetUserId(), model);
            if (!success) return BadRequest("Cập nhật thất bại hoặc hồ sơ không tồn tại.");

            // Unit of Work thực hiện SaveChanges
            var result = await _unitOfWork.CompleteAsync();
            return result > 0 ? Ok("Cập nhật thành công (Thông tin định danh được giữ nguyên).") : StatusCode(500, "Lỗi khi lưu dữ liệu.");
        }
    }
}