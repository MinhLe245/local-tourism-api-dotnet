using LocalTourism.Application.DTOs.Customer;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomerController(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _customerRepo.GetUsersAsync();

            var result = users.Select(u => new CustomerDTO
            {
                Id = u.Id,
                Email = u.Email,
                Phone = u.Phone,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,

                
                FullName = u.CustomerProfile?.FullName ?? "Chưa cập nhật",
                Address = u.CustomerProfile?.Address,
                Gender = u.CustomerProfile?.Gender,
                Avatar = u.CustomerProfile?.Avatar,
                DateOfBirth = u.CustomerProfile?.DateOfBirth
            }).ToList();

            return Ok(result);
        }

        [HttpPut("toggle/{id}")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var success = await _customerRepo.ToggleStatusAsync(id);
            if (!success) return NotFound("Không tìm thấy khách hàng");

            return Ok(new { message = "Cập nhật trạng thái thành công" });
        }
    }
}
