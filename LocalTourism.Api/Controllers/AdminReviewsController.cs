using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminReviewsController : ControllerBase
    {
        private readonly IAdminReviewRepository _adminReviewRepository;
        private readonly AppDbContext _context;

        public AdminReviewsController(
            IAdminReviewRepository adminReviewRepository,
            AppDbContext context)
        {
            _adminReviewRepository = adminReviewRepository;
            _context = context;
        }

        [HttpGet("business-summary")]
        public async Task<IActionResult> GetBusinessReviewSummary()
        {
            var data = await _adminReviewRepository.GetBusinessReviewSummaryAsync();

            return Ok(new
            {
                success = true,
                message = "Lấy thống kê đánh giá theo doanh nghiệp thành công",
                data
            });
        }

        [HttpPut("{reviewId}/hide")]
        public async Task<IActionResult> HideReview(int reviewId)
        {
            var result = await _adminReviewRepository.HideReviewAsync(reviewId);

            if (!result)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Không tìm thấy đánh giá"
                });
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Ẩn đánh giá thành công"
            });
        }

        [HttpPut("{reviewId}/show")]
        public async Task<IActionResult> ShowReview(int reviewId)
        {
            var result = await _adminReviewRepository.ShowReviewAsync(reviewId);

            if (!result)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Không tìm thấy đánh giá"
                });
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Hiện đánh giá thành công"
            });
        }
    }
}