using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceStatisticsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public ResourceStatisticsController(IUnitOfWork uow)
        {
            _uow = uow;
        }

      
        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview([FromQuery] int? year)
        {
            var selectedYear = year ?? DateTime.Now.Year;
            var data = await _uow.ResourceStatistics.GetOverviewAsync(selectedYear);

            return Ok(new
            {
                success = true,
                message = "Lấy thống kê tài nguyên thành công",
                year = selectedYear,
                data
            });
        }

      
        [HttpGet("yearly")]
        public async Task<IActionResult> GetYearly(
            [FromQuery] int fromYear = 2023,
            [FromQuery] int toYear = 2026)
        {
            if (fromYear > toYear)
                return BadRequest(new { success = false, message = "fromYear phải nhỏ hơn hoặc bằng toYear" });

            var data = await _uow.ResourceStatistics.GetYearlyAsync(fromYear, toYear);

            return Ok(new
            {
                success = true,
                message = "Lấy thống kê theo năm thành công",
                data
            });
        }
    }
}