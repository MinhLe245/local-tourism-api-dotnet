using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RevenueStatisticsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public RevenueStatisticsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Tổng quan dashboard
        /// </summary>
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            try
            {
                var result = await _unitOfWork.RevenueStatistics.GetDashboardSummaryAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }

        /// <summary>
        /// Doanh thu theo ngày trong tháng
        /// </summary>
        [HttpGet("revenue/day")]
        public async Task<IActionResult> GetRevenueByDay(
            [FromQuery] int? year,
            [FromQuery] int? month)
        {
            try
            {
                var y = year ?? DateTime.Now.Year;
                var m = month ?? DateTime.Now.Month;

                if (m < 1 || m > 12)
                    return BadRequest("Tháng phải từ 1 đến 12.");

                var result = await _unitOfWork.RevenueStatistics.GetRevenueByDayAsync(y, m);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }

        /// <summary>
        /// Doanh thu theo tháng trong năm
        /// </summary>
        [HttpGet("revenue/month")]
        public async Task<IActionResult> GetRevenueByMonth([FromQuery] int? year)
        {
            try
            {
                var y = year ?? DateTime.Now.Year;

                var result = await _unitOfWork.RevenueStatistics.GetRevenueByMonthAsync(y);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }

        /// <summary>
        /// Doanh thu theo năm
        [HttpGet("revenue/year")]
        public async Task<IActionResult> GetRevenueByYear(
            [FromQuery] int lastNYears = 5)
        {
            try
            {
                if (lastNYears < 1 || lastNYears > 20)
                    return BadRequest("lastNYears phải từ 1 đến 20.");

                var result = await _unitOfWork.RevenueStatistics.GetRevenueByYearAsync(lastNYears);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }

        /// <summary>
        /// Top doanh nghiệp doanh thu cao nhất
        [HttpGet("top-business/revenue")]
        public async Task<IActionResult> GetTopBusinessByRevenue(
            [FromQuery] int? year,
            [FromQuery] int? month,
            [FromQuery] int top = 3)
        {
            try
            {
                var y = year ?? DateTime.Now.Year;

                if (top < 1 || top > 20)
                    return BadRequest("top phải từ 1 đến 20.");

                var result = await _unitOfWork.RevenueStatistics
                    .GetTopBusinessByRevenueAsync(y, month, top);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }

        /// <summary>
        /// Top doanh nghiệp có nhiều booking nhất
        /// </summary>
        [HttpGet("top-business/booking")]
        public async Task<IActionResult> GetTopBusinessByBooking(
            [FromQuery] int? year,
            [FromQuery] int? month,
            [FromQuery] int top = 3)
        {
            try
            {
                var y = year ?? DateTime.Now.Year;

                if (top < 1 || top > 20)
                    return BadRequest("top phải từ 1 đến 20.");

                var result = await _unitOfWork.RevenueStatistics
                    .GetTopBusinessByBookingAsync(y, month, top);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }

        /// <summary>
        /// Doanh thu theo loại dịch vụ
        [HttpGet("revenue/category")]
        public async Task<IActionResult> GetRevenueByCategory(
            [FromQuery] int? year,
            [FromQuery] int? month)
        {
            try
            {
                var y = year ?? DateTime.Now.Year;

                var result = await _unitOfWork.RevenueStatistics
                    .GetRevenueByCategoryAsync(y, month);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }
    }
}