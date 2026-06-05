using LocalTourism.Application.DTOs;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.API.Controllers
{
    [ApiController]
    [Route("api/business-wallets")]
    public class BusinessWalletsController : ControllerBase
    {
        private readonly IBusinessWalletRepository _walletRepo;
        private readonly AppDbContext _context;

        public BusinessWalletsController(
            IBusinessWalletRepository walletRepo,
            AppDbContext context)
        {
            _walletRepo = walletRepo;
            _context = context;
        }

        [HttpGet("{businessId:int}")]
        public async Task<IActionResult> GetByBusinessId(int businessId)
        {
            var wallet = await _walletRepo.GetByBusinessIdAsync(businessId);

            if (wallet == null)
            {
                return Ok(new BusinessWalletDTO
                {
                    Id = 0,
                    BusinessId = businessId,
                    Commission = 0,
                    UnpaidFees = 0,
                    TotalRevenue = 0,
                    LastUpdate = DateTime.Now
                });
            }

            return Ok(new BusinessWalletDTO
            {
                Id = wallet.Id,
                BusinessId = wallet.BusinessId,
                Commission = wallet.Commission,
                UnpaidFees = wallet.UnpaidFees,
                TotalRevenue = wallet.TotalRevenue,
                LastUpdate = wallet.LastUpdate
            });
        }

        [HttpGet("{businessId:int}/finance")]
        public async Task<IActionResult> GetBusinessFinance(int businessId)
        {
            var payments = await _context.Payments
                .Include(p => p.Booking)
                .Where(p => p.BusinessId == businessId)
                .OrderByDescending(p => p.TransactionDate)
                .ToListAsync();

            var completedPaidPayments = payments
                 .Where(p =>
                  p.Booking.Status == 3  &&
                  p.Status == 2)
                .ToList();

            var dto = new BusinessFinanceDTO
            {
                BusinessId = businessId,

                TotalBookings = payments
                    .Select(p => p.BookingId)
                    .Distinct()
                    .Count(),

                CompletedBookings = completedPaidPayments
                    .Select(p => p.BookingId)
                    .Distinct()
                    .Count(),

                TotalRevenue = payments.Sum(p => p.BusinessAmount),

                CompletedRevenue = completedPaidPayments.Sum(p => p.BusinessAmount),

                PendingRevenue = payments
                    .Where(p =>
                        p.Booking.Status != 2 ||
                        p.Booking.PaymentStatus != 2)
                    .Sum(p => p.BusinessAmount),

                Bookings = payments
                    .GroupBy(p => p.BookingId)
                    .Select(g =>
                    {
                        var p = g.OrderByDescending(x => x.TransactionDate).First();
                        var b = p.Booking;

                        return new BusinessBookingFinanceDTO
                        {
                            BookingId = b.Id,
                            BookingCode = b.BookingCode,
                            CustomerName = b.CustomerFullName,
                            TotalPrice = b.TotalPrice,
                            BusinessAmount = g.Sum(x => x.BusinessAmount),
                            CommissionAmount = g.Sum(x => x.CommissionAmount),
                            BookingStatus = b.Status,
                            PaymentStatus = p.Status,
                            PaymentMethod = b.PaymentMethod,
                            CreatedAt = b.CreatedAt
                        };
                    })
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList(),

                RevenueNotifications = completedPaidPayments
                    .GroupBy(p => p.BookingId)
                    .Select(g =>
                    {
                        var p = g.OrderByDescending(x => x.TransactionDate).First();
                        var b = p.Booking;
                        var amount = g.Sum(x => x.BusinessAmount);

                        return new BusinessRevenueNotificationDTO
                        {
                            BookingId = b.Id,
                            BookingCode = b.BookingCode,
                            Amount = amount,
                            Message = $"Đơn {b.BookingCode} đã hoàn thành và đã quyết toán. Cộng {amount:N0}đ vào doanh thu business.",
                            Date = p.TransactionDate
                        };
                    })
                    .OrderByDescending(x => x.Date)
                    .ToList()
            };

            return Ok(dto);
        }
    }
}