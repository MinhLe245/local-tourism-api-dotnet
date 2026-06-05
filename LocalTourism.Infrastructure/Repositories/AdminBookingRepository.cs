using LocalTourism.Application.Interfaces.Repositories;
using LocalTourism.Domain.DTOs.Admin;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class AdminBookingRepository : IAdminBookingRepository
    {
        private readonly AppDbContext _context;

        public AdminBookingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AdminBookingStatisticDTO> GetStatisticsAsync()
        {
            var bookings = _context.Bookings.AsQueryable();

            return new AdminBookingStatisticDTO
            {
                TotalBookings = await bookings.CountAsync(),

                PendingBookings = await bookings.CountAsync(x => x.Status == 0),

                WaitingPaymentBookings = await bookings.CountAsync(x => x.Status == 1),

                PaidBookings = await bookings.CountAsync(x => x.Status == 2),

                CompletedBookings = await bookings.CountAsync(x => x.Status == 3),

                CancelledBookings = await bookings.CountAsync(x => x.Status == 4),

                TotalRevenue = await bookings
                    .Where(x => x.Status == 2 || x.Status == 3)
                    .SumAsync(x => x.TotalPrice)
            };
        }

        public async Task<object> GetBookingsAsync(
            int pageNumber,
            int pageSize,
            byte? status,
            string? keyword)
        {
            var query = _context.Bookings.AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(x =>
                    x.BookingCode.Contains(keyword) ||
                    (x.CustomerFullName != null && x.CustomerFullName.Contains(keyword)) ||
                    (x.CustomerEmail != null && x.CustomerEmail.Contains(keyword)) ||
                    (x.CustomerPhone != null && x.CustomerPhone.Contains(keyword))
                );
            }

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new AdminBookingListDTO
                {
                    Id = x.Id,
                    BookingCode = x.BookingCode,
                    CustomerFullName = x.CustomerFullName,
                    CustomerEmail = x.CustomerEmail,
                    CustomerPhone = x.CustomerPhone,
                    TotalPrice = x.TotalPrice,

                    Status = x.Status,
                    StatusText =
                        x.Status == 0 ? "Chờ xác nhận" :
                        x.Status == 1 ? "Chờ thanh toán" :
                        x.Status == 2 ? "Đã thanh toán" :
                        x.Status == 3 ? "Hoàn thành dịch vụ" :
                        x.Status == 4 ? "Đã hủy" :
                        "Không xác định",

                    PaymentMethod = x.PaymentMethod,
                    PaymentMethodText = x.PaymentMethod == 0
                        ? "Online"
                        : "Offline",

                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            return new
            {
                totalItems,
                pageNumber,
                pageSize,
                totalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
                items
            };
        }

        public async Task<AdminBookingListDTO?> GetBookingByIdAsync(int id)
        {
            return await _context.Bookings
                .Where(x => x.Id == id)
                .Select(x => new AdminBookingListDTO
                {
                    Id = x.Id,
                    BookingCode = x.BookingCode,
                    CustomerFullName = x.CustomerFullName,
                    CustomerEmail = x.CustomerEmail,
                    CustomerPhone = x.CustomerPhone,
                    TotalPrice = x.TotalPrice,

                    Status = x.Status,
                    StatusText =
                        x.Status == 0 ? "Chờ xác nhận" :
                        x.Status == 1 ? "Chờ thanh toán" :
                        x.Status == 2 ? "Đã thanh toán" :
                        x.Status == 3 ? "Hoàn thành dịch vụ" :
                        x.Status == 4 ? "Đã hủy" :
                        "Không xác định",

                    PaymentMethod = x.PaymentMethod,
                    PaymentMethodText = x.PaymentMethod == 0
                        ? "Online"
                        : "Offline",

                    CreatedAt = x.CreatedAt
                })
                .FirstOrDefaultAsync();
        }
    }
}