using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class AdminReviewRepository : IAdminReviewRepository
    {
        private readonly AppDbContext _context;

        public AdminReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<BusinessReviewSummaryDTO>> GetBusinessReviewSummaryAsync()
        {
            var businesses = await _context.BusinessProfiles
                .Include(b => b.Services)
                    .ThenInclude(s => s.ServiceReviews)
                        .ThenInclude(r => r.Booking)
                .Where(b => b.Services.Any(s => s.ServiceReviews.Any()))
                .Select(b => new BusinessReviewSummaryDTO
                {
                    BusinessId = b.Id,
                    BusinessName = b.BusinessName,

                    TotalServices = b.Services
                        .Where(s => !s.IsDeleted)
                        .Count(),

                    TotalReviews = b.Services
                        .Where(s => !s.IsDeleted)
                        .SelectMany(s => s.ServiceReviews)
                        .Count(),

                    AverageRating = b.Services
                        .Where(s => !s.IsDeleted)
                        .SelectMany(s => s.ServiceReviews)
                        .Any()
                            ? Math.Round(
                                b.Services
                                    .Where(s => !s.IsDeleted)
                                    .SelectMany(s => s.ServiceReviews)
                                    .Average(r => r.Rating),
                                1
                            )
                            : 0,

                    LowRatingCount = b.Services
                        .Where(s => !s.IsDeleted)
                        .SelectMany(s => s.ServiceReviews)
                        .Count(r => r.Rating <= 2),

                    Services = b.Services
                        .Where(s => !s.IsDeleted && s.ServiceReviews.Any())
                        .Select(s => new ServiceReviewSummaryDTO
                        {
                            ServiceId = s.Id,
                            ServiceName = s.Name,

                            TotalReviews = s.ServiceReviews.Count(),

                            AverageRating = s.ServiceReviews.Any()
                                ? Math.Round(s.ServiceReviews.Average(r => r.Rating), 1)
                                : 0,

                            LowRatingCount = s.ServiceReviews.Count(r => r.Rating <= 2),

                            Reviews = s.ServiceReviews
                                .OrderByDescending(r => r.CreatedAt)
                                .Select(r => new ReviewItemDTO
                                {
                                    Id = r.Id,

                                    CustomerName = r.Booking != null &&
                                                   r.Booking.CustomerFullName != null
                                        ? r.Booking.CustomerFullName
                                        : "Không xác định",

                                    Rating = r.Rating,
                                    Title = r.Title,
                                    Content = r.Content,
                                    ReplyContent = r.ReplyContent,
                                    IsHidden = r.IsHidden,
                                    CreatedAt = r.CreatedAt
                                })
                                .ToList()
                        })
                        .OrderByDescending(s => s.AverageRating)
                        .ToList()
                })
                .OrderByDescending(b => b.LowRatingCount)
                .ThenBy(b => b.AverageRating)
                .ToListAsync();

            return businesses;
        }

        public async Task<bool> HideReviewAsync(int reviewId)
        {
            var review = await _context.ServiceReviews.FindAsync(reviewId);

            if (review == null) return false;

            review.IsHidden = true;
            return true;
        }

        public async Task<bool> ShowReviewAsync(int reviewId)
        {
            var review = await _context.ServiceReviews.FindAsync(reviewId);

            if (review == null) return false;

            review.IsHidden = false;
            return true;
        }
    }
}