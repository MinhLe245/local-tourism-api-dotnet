using LocalTourism.Application.Interfaces;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.API.Controllers.Admin
{
    [Route("api/admin/bookings")]
    [ApiController]
    public class AdminBookingController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminBookingController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // thống kê dashboard booking
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            try
            {
                var result = await _unitOfWork.AdminBookings.GetStatisticsAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Lỗi khi lấy thống kê booking.",
                    error = ex.Message
                });
            }
        }

        // danh sách booking + filter + search + phân trang
        [HttpGet]
        public async Task<IActionResult> GetBookings(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] byte? status = null,
            [FromQuery] string? keyword = null)
        {
            try
            {
                if (pageNumber <= 0)
                    pageNumber = 1;

                if (pageSize <= 0)
                    pageSize = 10;

                var result = await _unitOfWork.AdminBookings.GetBookingsAsync(
                    pageNumber,
                    pageSize,
                    status,
                    keyword
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Lỗi khi lấy danh sách booking.",
                    error = ex.Message
                });
            }
        }

        // chi tiết 1 booking
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            try
            {
                var result = await _unitOfWork.AdminBookings.GetBookingByIdAsync(id);

                if (result == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy booking."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Lỗi khi lấy chi tiết booking.",
                    error = ex.Message
                });
            }
        }
    }
}