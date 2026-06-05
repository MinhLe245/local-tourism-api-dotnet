// RemindPaymentBackgroundService.cs
using LocalTourism.Application.Interfaces;
using LocalTourism.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class RemindPaymentBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RemindPaymentBackgroundService> _logger;

    public RemindPaymentBackgroundService(IServiceProvider serviceProvider, ILogger<RemindPaymentBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🔔 RemindPaymentJob bắt đầu chạy...");

        while (!stoppingToken.IsCancellationRequested)
        {
            await RunRemindJobAsync();

            // ===== TEST: chạy lại sau 1 phút =====
            // Khi dùng thật: đổi thành chờ đến 8h sáng hôm sau (xem bên dưới)
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            // ===== PRODUCTION: bỏ comment phần này, xóa Delay 1 phút =====
            // var now = DateTime.Now;
            // var nextRun = DateTime.Today.AddHours(8);
            // if (now >= nextRun) nextRun = nextRun.AddDays(1);
            // var delay = nextRun - now;
            // _logger.LogInformation($"⏰ Job sẽ chạy lại lúc {nextRun:HH:mm dd/MM/yyyy}");
            // await Task.Delay(delay, stoppingToken);
        }
    }

    private async Task RunRemindJobAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var mailService = scope.ServiceProvider.GetRequiredService<IMailService>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        try
        {
            var targetDate = DateTime.Now.AddDays(3).Date;

            var bookings = await unitOfWork.Bookings.GetAll()
                .Include(b => b.Details)
                .Where(b => b.PaymentMethod == 0
                         && b.PaymentStatus == 0
                         && b.IsReminderSent == false)
                .ToListAsync();

            var remindList = bookings
                .Where(b => b.Details.Any() && b.Details.Min(d => d.CheckinDate).Date == targetDate)
                .ToList();

            _logger.LogInformation($"📋 Tìm thấy {remindList.Count} đơn cần nhắc (CheckIn: {targetDate:dd/MM/yyyy})");

            int sentCount = 0;
            foreach (var b in remindList)
            {
                try
                {
                    string paymentUrl = $"http://localhost:5173/checkout?code={b.BookingCode}";
                    DateTime minCheckIn = b.Details.Min(d => d.CheckinDate);

                    await mailService.SendPaymentReminderEmailAsync(
                        b.CustomerEmail ?? "",
                        b.CustomerFullName ?? "Khách hàng",
                        b.BookingCode,
                        b.TotalPrice,
                        minCheckIn,
                        paymentUrl
                    );

                    b.IsReminderSent = true;
                    sentCount++;
                    _logger.LogInformation($"✅ Đã gửi mail: {b.BookingCode} -> {b.CustomerEmail}");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"❌ Lỗi gửi mail đơn {b.BookingCode}: {ex.Message}");
                }
            }

            await unitOfWork.CompleteAsync();
            _logger.LogInformation($"🎉 Hoàn tất: gửi {sentCount}/{remindList.Count} email.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"❌ Lỗi job remind: {ex.Message}");
        }
    }
}