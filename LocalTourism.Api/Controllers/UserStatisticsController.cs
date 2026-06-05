using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserStatisticsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserStatisticsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetUserStatistics([FromQuery] int? year)
        {
            try
            {
                var result = await _unitOfWork.UserStatistics.GetUserStatisticsAsync(year);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }
    }
}