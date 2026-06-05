using LocalTourism.Domain.DTOs.ReviewService;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Application.Interfaces;

namespace LocalTourism.WebApi.Controllers
{
    // [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IServiceReviewRepository _reviewrepo;

        public ReviewsController(
            IUnitOfWork uow,
            ICloudinaryService cloudinaryService,
            IServiceReviewRepository reviewrepo)
        {
            _uow = uow;
            _cloudinaryService = cloudinaryService;
            _reviewrepo = reviewrepo;
        }

        [HttpGet("prepare/{detailId}")]
        public async Task<IActionResult> PrepareReview(int detailId)
        {
            var userId = GetUserId();

            if (userId == 0)
                return Unauthorized("Bạn cần đăng nhập.");

            var canReview = await _reviewrepo.CanUserReviewAsync(detailId, userId);

            if (!canReview)
                return BadRequest("Bạn không có quyền đánh giá đơn hàng này (Đơn hàng chưa hoàn thành hoặc đã được đánh giá).");

            var info = await _reviewrepo.GetBookingDetailForReviewAsync(detailId, userId);

            if (info == null)
                return NotFound("Không tìm thấy thông tin chi tiết đặt phòng.");

            return Ok(info);
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitReview([FromForm] CreateServiceReviewDTO dto)
        {
            var userId = GetUserId();

            if (userId == 0)
                return Unauthorized("Bạn cần đăng nhập.");

            bool canReview = await _reviewrepo.CanUserReviewAsync(dto.BookingId, userId);

            if (!canReview)
                return BadRequest("Yêu cầu không hợp lệ. Đơn hàng phải ở trạng thái hoàn thành và chưa được đánh giá.");

            string imageUrlsString = string.Empty;

            if (dto.Images != null && dto.Images.Any())
            {
                var tasks = dto.Images.Select(file => _cloudinaryService.UploadImageAsync(file));
                var results = await Task.WhenAll(tasks);

                imageUrlsString = string.Join(
                    ",",
                    results.Where(url => !string.IsNullOrEmpty(url))
                );
            }

            var review = new ServiceReview
            {
                ServiceId = dto.ServiceId,
                UserId = userId,
                BookingId = dto.BookingId,
                Rating = dto.Rating,
                Title = dto.Title,
                Content = dto.Content,
                ImageUrls = imageUrlsString,
                IsHidden = false,
                UsefulCount = 0,
                ReplyContent = dto.ReplyContent,
                RepliedAt = dto.RepliedAt,
                CreatedAt = DateTime.Now
            };

            var created = await _reviewrepo.CreateReviewAsync(review);

            if (!created)
                return BadRequest("Lỗi logic: Không thể tạo đánh giá.");

            var result = await _uow.CompleteAsync();

            if (result > 0)
            {
                return Ok(new
                {
                    message = "Đánh giá của bạn đã được gửi thành công!",
                    data = review
                });
            }

            return BadRequest("Không thể lưu đánh giá. Vui lòng thử lại.");
        }

        [HttpGet("my-history")]
        public async Task<IActionResult> GetMyHistory()
        {
            var userId = GetUserId();

            if (userId == 0)
                return Unauthorized("Bạn cần đăng nhập.");

            var history = await _reviewrepo.GetReviewHistoryByCustomerAsync(userId);

            return Ok(history);
        }

        [AllowAnonymous]
        [HttpGet("service/{serviceId}")]
        public async Task<IActionResult> GetPublicReviewsByService(int serviceId)
        {
            var reviews = await _reviewrepo.GetPublicReviewsByServiceAsync(serviceId);

            return Ok(reviews);
        }

        [AllowAnonymous]
        [HttpGet("average/service/{serviceId}")]
        public async Task<IActionResult> GetServiceAverage(int serviceId)
        {
            var avg = await _reviewrepo.GetAverageRatingByServiceAsync(serviceId);

            return Ok(new
            {
                serviceId,
                averageRating = Math.Round(avg, 1)
            });
        }

        [AllowAnonymous]
        [HttpGet("average/business/{businessId}")]
        public async Task<IActionResult> GetBusinessAverage(int businessId)
        {
            var avg = await _reviewrepo.GetAverageRatingByBusinessAsync(businessId);

            return Ok(new
            {
                businessId,
                averageRating = Math.Round(avg, 1)
            });
        }

        [HttpGet("business/my-reviews")]
        public async Task<IActionResult> GetMyBusinessReviews()
        {
            var userId = GetUserId();

            if (userId == 0)
                return Unauthorized("Bạn cần đăng nhập.");

            var reviews = await _reviewrepo.GetReviewsByBusinessOwnerAsync(userId);

            return Ok(reviews);
        }

        private int GetUserId()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim) : 0;
        }
    }
}