using LocalTourism.Domain.DTOs.ReviewService;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Infrastructure.Repositories
{
    public class ServiceReviewRepository : IServiceReviewRepository
    {
        private readonly AppDbContext _context;

        public ServiceReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ReviewBookingInfoDTO?> GetBookingDetailForReviewAsync(int detailId, int userId)
        {
            return await _context.BookingDetails
                .Include(bd => bd.Booking)
                    .ThenInclude(b => b.User)
                .Include(bd => bd.ServiceOption)
                    .ThenInclude(so => so.Service)
                .Where(bd => bd.Id == detailId && bd.Booking.UserId == userId)
                .Select(bd => new ReviewBookingInfoDTO
                {
                    ServiceId = bd.ServiceOption.ServiceId,
                    ServiceName = bd.ServiceOption.Service.Name,
                    Thumbnail = bd.ServiceOption.Service.Image,
                    OptionName = bd.ServiceOption.Name,

                    Quantity = bd.Quantity,
                    Price = bd.UnitPrice,
                    StartDate = bd.CheckinDate
                })
                .FirstOrDefaultAsync();
        }

        // Tính trung bình Rating cho 1 Dịch vụ
        public async Task<double> GetAverageRatingByServiceAsync(int serviceId)
        {
            var ratings = await _context.ServiceReviews
                .Where(r => r.ServiceId == serviceId && !r.IsHidden)
                .Select(r => (double)r.Rating)
                .ToListAsync();

            return ratings.Any() ? ratings.Average() : 0;
        }

        // Tính trung bình Rating cho Doanh nghiệp (Tổng điểm / Tổng lượt đánh giá)
        public async Task<double> GetAverageRatingByBusinessAsync(int businessId)
        {
            var query = _context.ServiceReviews
                .Include(r => r.Service)
                .Where(r => r.Service.BusinessId == businessId && !r.IsHidden);

            int totalReviews = await query.CountAsync();
            if (totalReviews == 0) return 0;

            double totalScore = await query.SumAsync(r => (double)r.Rating);
            return totalScore / totalReviews;
        }

        // Lịch sử đánh giá của khách hàng (Hiển thị kèm tên dịch vụ để khách dễ nhớ)
        public async Task<List<ServiceReview>> GetReviewHistoryByCustomerAsync(int userId)
        {
            return await _context.ServiceReviews
                .Include(r => r.Service)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
        public async Task<bool> CanUserReviewAsync(int bookingId, int userId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b =>
                    b.Id == bookingId &&
                    b.UserId == userId);

            if (booking == null)
                return false;

            if (booking.Status != 3)
                return false;

            var isAlreadyReviewed = await _context.ServiceReviews
                .AnyAsync(r =>
                    r.BookingId == bookingId &&
                    r.UserId == userId);

            return !isAlreadyReviewed;
        }
        public async Task<bool> CreateReviewAsync(ServiceReview review)
        {
            _context.ServiceReviews.Add(review);
            return true;
        }
        public async Task<BookingDetail?> GetBookingDetailEntityAsync(int detailId, int userId)
        {
            return await _context.BookingDetails
                .Include(bd => bd.Booking)
                .Include(bd => bd.ServiceOption)
                .FirstOrDefaultAsync(bd =>
                    bd.Id == detailId &&
                    bd.Booking.UserId == userId);
        }
        public async Task<List<ServiceReview>> GetPublicReviewsByServiceAsync(int serviceId)
        {
            return await _context.ServiceReviews
                .Include(r => r.User)
                .Include(r => r.Service)
                .Where(r => r.ServiceId == serviceId && !r.IsHidden)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
        public async Task<List<ServiceReview>> GetReviewsByBusinessOwnerAsync(int userId)
        {
            var business = await _context.BusinessProfiles
                .FirstOrDefaultAsync(b => b.UserId == userId);

            if (business == null)
                return new List<ServiceReview>();

            return await _context.ServiceReviews
                .Include(r => r.User)
                .Include(r => r.Service)
                .Where(r => r.Service.BusinessId == business.Id && !r.IsHidden)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}
