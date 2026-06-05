using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class ResourceStatisticsRepository : IResourceStatisticsRepository
    {
        private readonly AppDbContext _context;

        public ResourceStatisticsRepository(AppDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────────
        // 1. Tổng quan + biểu đồ tháng
        // ─────────────────────────────────────────────
        public async Task<ResourceStatisticsDTO> GetOverviewAsync(int year)
        {
            // Tổng số (toàn thời gian)
            var totalPosts = await _context.Posts.CountAsync();
            var totalServices = await _context.Services.CountAsync();
            var totalReviews = await _context.ServiceReviews.CountAsync();
            var totalPlaces = await _context.Places.CountAsync();
            var totalBookings = await _context.Bookings.CountAsync();

            // Booking: doanh thu (status 2 = Đã thanh toán, 3 = Hoàn thành)
            var totalRevenue = await _context.Bookings
                .Where(b => b.Status == 2 || b.Status == 3)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            // Review: điểm TB + số ẩn
            var avgRating = await _context.ServiceReviews.AverageAsync(r => (double?)r.Rating) ?? 0;
            var hiddenReviews = await _context.ServiceReviews.CountAsync(r => r.IsHidden);

            // Biểu đồ trạng thái booking
            var bookingStatusChart = await _context.Bookings
                .GroupBy(b => b.Status)
                .Select(g => new BookingStatusDTO
                {
                    Status = g.Key,
                    StatusName = GetStatusName(g.Key),
                    Total = g.Count()
                })
                .ToListAsync();

            // Phân phối sao (1-5)
            var ratingDistribution = await _context.ServiceReviews
                .GroupBy(r => r.Rating)
                .Select(g => new RatingDistributionDTO
                {
                    Star = g.Key,
                    Count = g.Count()
                })
                .OrderBy(x => x.Star)
                .ToListAsync();

            // Biểu đồ tháng trong năm được chọn
            var monthlyChart = new List<MonthlyResourceDTO>();
            for (int m = 1; m <= 12; m++)
            {
                monthlyChart.Add(new MonthlyResourceDTO
                {
                    Month = m,
                    Posts = await _context.Posts.CountAsync(x => x.CreatedAt.Year == year && x.CreatedAt.Month == m),
                    Services = await _context.Services.CountAsync(x => x.CreatedAt.Year == year && x.CreatedAt.Month == m),
                    Reviews = await _context.ServiceReviews.CountAsync(x => x.CreatedAt.Year == year && x.CreatedAt.Month == m),
                    Places = await _context.Places.CountAsync(x => x.CreatedAt.Year == year && x.CreatedAt.Month == m),
                    Bookings = await _context.Bookings.CountAsync(x => x.CreatedAt.Year == year && x.CreatedAt.Month == m),
                });
            }

            return new ResourceStatisticsDTO
            {
                TotalPosts = totalPosts,
                TotalServices = totalServices,
                TotalReviews = totalReviews,
                TotalPlaces = totalPlaces,
                TotalBookings = totalBookings,
                TotalRevenue = totalRevenue,
                AverageRating = Math.Round(avgRating, 1),
                HiddenReviews = hiddenReviews,

                ResourcePieChart = new List<ChartItemDTO>
                {
                    new() { Name = "Bài viết",   Value = totalPosts },
                    new() { Name = "Dịch vụ",    Value = totalServices },
                    new() { Name = "Đánh giá",   Value = totalReviews },
                    new() { Name = "Địa điểm",   Value = totalPlaces },
                    new() { Name = "Booking",     Value = totalBookings }
                },

                MonthlyChart = monthlyChart,
                BookingStatusChart = bookingStatusChart,
                RatingDistribution = ratingDistribution
            };
        }

        // ─────────────────────────────────────────────
        // 2. Thống kê theo năm
        // ─────────────────────────────────────────────
        public async Task<List<YearlyResourceDTO>> GetYearlyAsync(int fromYear, int toYear)
        {
            var result = new List<YearlyResourceDTO>();

            for (int y = fromYear; y <= toYear; y++)
            {
                result.Add(new YearlyResourceDTO
                {
                    Year = y,
                    Posts = await _context.Posts.CountAsync(x => x.CreatedAt.Year == y),
                    Services = await _context.Services.CountAsync(x => x.CreatedAt.Year == y),
                    Reviews = await _context.ServiceReviews.CountAsync(x => x.CreatedAt.Year == y),
                    Places = await _context.Places.CountAsync(x => x.CreatedAt.Year == y),
                    Bookings = await _context.Bookings.CountAsync(x => x.CreatedAt.Year == y),
                });
            }

            return result;
        }

        // ─────────────────────────────────────────────
        // Helper
        // ─────────────────────────────────────────────
        private static string GetStatusName(byte status) => status switch
        {
            0 => "Chờ xử lý",
            1 => "Chưa thanh toán",
            2 => "Đã thanh toán",
            3 => "Hoàn thành dịch vụ",
            4 => "Đã hủy",
            _ => "Không xác định"
        };
    }
}