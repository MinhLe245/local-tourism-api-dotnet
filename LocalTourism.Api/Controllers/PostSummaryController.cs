using LocalTourism.Domain.DTOs.Post;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
//[Authorize(Role ="1")]
    public class PostSummaryController : ControllerBase
    {

        private readonly IPostRepository _repo;
        public PostSummaryController (IPostRepository repo)
        {
            _repo = repo;
        }
        // thong ke 
        [HttpGet("statistics")]
        public async Task<ActionResult<PostSummaryDTO>> GetPostStatistics()
        {
            try
            {
                var stats = await _repo.GetPostStatsAsync();

                if (stats == null)
                {
                    return NotFound("Không thể lấy dữ liệu thống kê.");
                }

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }
        // lay các post theo phân trang
        [HttpGet("admin-management")]
        public async Task<IActionResult> GetAdminManagement([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var summary = await _repo.GetPostStatsAsync();

            var (posts, total) = await _repo.GetPostsForAdminAsync(page, size);
            return Ok(new
            {
                Summary = summary,
                Data = posts, 
                TotalCount = total
            });
        }

    }
}
