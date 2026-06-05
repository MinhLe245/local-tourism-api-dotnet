using LocalTourism.Application.Interfaces;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
// Thay 'YourDbContext' bằng tên class DbContext thật của bạn (ví dụ: ApplicationDbContext)
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Application
{
    public class PaymentReminderService : IPaymentReminderService
    {
        private readonly AppDbContext _context; // Dùng trực tiếp Context cho nhẹ đầu
        private readonly IMailService _mailService;

        public PaymentReminderService(AppDbContext context, IMailService mailService)
        {
            _context = context;
            _mailService = mailService;
        }

        public async Task ProcessDailyRemindersAsync()
        {
            var targetDate = DateTime.Now.AddDays(3).Date;

            // Dùng _context.Set<Booking>() là lấy được bảng Booking ra để Include thoải mái
            var bookings = await _context.Set<Booking>()
                .Include(b => b.Details)
                .Where(b => b.PaymentMethod == 2 && b.PaymentStatus == 0)
                .ToListAsync();

            // Lọc logic ngày trên RAM (Linq to Objects) để tránh lỗi SQL
            var remindList = bookings
                .Where(b => b.Details.Any() && b.Details.Min(d => d.CheckinDate).Date == targetDate)
                .ToList();

            foreach (var booking in remindList)
            {
                try
                {
                    string paymentUrl = $"https://yourwebsite.com/checkout?code={booking.BookingCode}";

                    await _mailService.SendPaymentReminderEmailAsync(
                        booking.CustomerEmail ?? "",
                        booking.CustomerFullName ?? "Khách hàng",
                        booking.BookingCode,
                        booking.TotalPrice,
                        booking.Details.Min(d => d.CheckinDate),
                        paymentUrl
                    );

                    // b.IsReminderSent = true; (Nếu đã có field này)
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi gửi mail: {ex.Message}");
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}