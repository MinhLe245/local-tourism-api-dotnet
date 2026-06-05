using LocalTourism.Domain.DTOs.Admin;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace LocalTourism.Infrastructure.Repositories
{
    public class AdminWalletRepository : IAdminWalletRepository
    {
        private readonly AppDbContext _context;

        public AdminWalletRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<AdminWalletDTO> GetAdminWalletAsync()
        {
            var wallet = await _context.AdminWallets.FirstOrDefaultAsync();
            var threeDaysAgo = DateTime.Now.AddDays(-3);

            // Tổng tiền khách đã thanh toán thành công
            var totalCustomerPaid = await _context.Payments
                .Where(p => p.Status == 2)
                .SumAsync(p => p.TotalAmount);

            // Thanh toán bị hủy
            var pendingPayout = await _context.Payments
                .Where(p => p.Booking.Status == 4
                         && p.Status == 3)
                .SumAsync(p => p.BusinessAmount);

            // Tổng tiền đã trả cho business (90%)
            var totalPaidOut = await _context.Payments
                .Include(b=> b.Booking)
                .Where(p => p.Status == 2 && p.Booking.Status == 3)
                .SumAsync(p => p.BusinessAmount);

            // Hoa hồng admin (10%)
            var commissionBalance = await _context.Payments
                .Where(p => p.Status == 2)
                .SumAsync(p => p.TotalAmount - p.BusinessAmount);

            return new AdminWalletDTO
            {
                TotalBalance = totalCustomerPaid,
                TotalPendingPayout = pendingPayout,
                TotalPaidOut = totalPaidOut,
                CommissionBalance = commissionBalance,
                BankName = wallet?.BankName ?? "N/A",
                AccountNumber = wallet?.AccountNumber ?? "N/A",
                AccountHolder = wallet?.AccountHolder ?? "N/A"
            };
        }
        public async Task<List<PayoutEligibleDTO>> GetEligiblePayoutsAsync()
        {
            var threeDaysAgo = DateTime.Now.AddDays(-3);

            return await _context.Bookings
                .Where(b => b.Status == 2 && b.UpdatedAt <= threeDaysAgo && b.PaymentStatus == 2)
                .Select(b => new PayoutEligibleDTO
                {
                    BookingId = b.Id,
                    BookingCode = b.BookingCode,

                    BusinessId = b.Details
                        .Select(d => d.ServiceOption.Service.BusinessId)
                        .FirstOrDefault(),

                    BusinessName = b.Details
                        .Select(d => d.ServiceOption.Service.BusinessProfile.BusinessName)
                        .FirstOrDefault(),

                    BusinessBankName = b.Details
                        .Select(d => d.ServiceOption.Service.BusinessProfile.BusinessBank.BankName)
                        .FirstOrDefault(),

                    BusinessAccountNumber = b.Details
                        .Select(d => d.ServiceOption.Service.BusinessProfile.BusinessBank.CardNumber)
                        .FirstOrDefault(),

                    BusinessAccountHolder = b.Details
                        .Select(d => d.ServiceOption.Service.BusinessProfile.BusinessBank.AccountHolder)
                        .FirstOrDefault(),
                    // 3. Tính toán tiền từ Payments
                    TotalAmount = b.Payments.Where(p => p.Status == 1).Sum(p => p.TotalAmount),
                    SystemFee = b.Payments.Where(p => p.Status == 1).Sum(p => p.CommissionAmount),
                    PayoutAmount = b.Payments.Where(p => p.Status == 1).Sum(p => p.BusinessAmount),

                    CompletionDate = b.UpdatedAt.Value,
                }).ToListAsync();
        }
        public async Task<bool> ConfirmPayoutAsync(int bookingId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var booking = await _context.Bookings
                    .Include(b => b.Payments)
                    .FirstOrDefaultAsync(b => b.Id == bookingId);

                var wallet = await _context.AdminWallets.FirstOrDefaultAsync();

                // Chặn nếu đơn đã thanh toán rồi (!b.IsSettled)
                if (booking == null || booking.PaymentStatus != 2 || wallet == null) return false;

                var payment = booking.Payments.FirstOrDefault(p => p.Status == 1);

                // 1. Chốt hoa hồng vào CommissionBalance của Admin
                wallet.CommissionBalance += payment.CommissionAmount;

                // 2. Ghi lịch sử giao dịch chi trả (Type = 2)
                var adminTrans = new AdminTransaction
                {
                    Amount = payment.BusinessAmount,
                    Type = 2,
                    PaymentId = payment.Id,
                    BusinessId = payment.BusinessId,
                    AdminWalletId = wallet.Id,
                    Description = $"Thanh toán cho đơn hàng #{booking.BookingCode}",
                    // Số dư Admin sau khi chi = Tổng thu hiện tại - Số tiền vừa chi
                    BalanceAfter = wallet.TotalBalance - payment.BusinessAmount,
                    TransactionDate = DateTime.Now
                };

                // 3. ĐÁNH DẤU ĐÃ THANH TOÁN (Cực kỳ quan trọng)
                booking.PaymentStatus = 3;

                _context.AdminTransactions.Add(adminTrans);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<List<AdminTransactionDTO>> GetTransactionsHistoryAsync(byte? type)
        {
            var query = _context.AdminTransactions.AsQueryable();
            if (type.HasValue) query = query.Where(t => t.Type == type);

            return await query.OrderByDescending(t => t.TransactionDate)
                .Select(t => new AdminTransactionDTO
                {
                    Id = t.Id,
                    Amount = t.Amount,
                    TypeName = t.Type == 1 ? "Thu khách" : (t.Type == 2 ? "Trả DN" : "Hoàn tiền"),
                    Description = t.Description,
                    BalanceAfter = t.BalanceAfter,
                    TransactionDate = t.TransactionDate,
                    BusinessName = t.Business.BusinessName,
                    BookingCode = t.Payment.Booking.BookingCode
                }).ToListAsync();
        }
        public async Task<List<AdminTransactionDTO>> GetAllSuccessfulPaymentsAsync()
        {
            return await _context.Payments
                .Include(p => p.Booking)
                    .ThenInclude(b => b.User) 
                .Where(p => p.Status == 2)
                .OrderByDescending(p => p.UpdatedAt)
                .Select(p => new AdminTransactionDTO
                {
                    Id = p.Id,
                    Amount = p.TotalAmount,
                    TransactionCode = p.TransactionCode,
                    TypeName = "Khách thanh toán",
                    Description =  p.Booking.CustomerFullName,
                    TransactionDate = p.UpdatedAt ?? DateTime.Now,
                    BookingCode = p.Booking.BookingCode,
                    BusinessName = p.Booking.Details.Select(d => d.ServiceOption.Service.BusinessProfile.BusinessName).FirstOrDefault(),
                    ServiceOptionName = p.Booking.Details.Select(d=> d.ServiceOption.Name).FirstOrDefault(),
                    ServiceName = p.Booking.Details.Select(n=> n.ServiceOption.Service.Name).FirstOrDefault(),
                    
                })
                .ToListAsync();
        }
        public async Task<List<CommissionReportDTO>> GetCommissionReportAsync()
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .Where(p => p.Status == 2)
                .OrderByDescending(p => p.UpdatedAt)
                .Select(p => new CommissionReportDTO
                {
                    PaymentId = p.Id,
                    BookingCode = p.Booking.BookingCode,
                    CustomerName = p.Booking.CustomerFullName,
                    TotalAmount = p.TotalAmount,
                    AdminCommission = p.TotalAmount * 0.1m,
                    BusinessAmount = p.TotalAmount * 0.9m,
                    TransactionDate = p.UpdatedAt ?? DateTime.Now
                })
                .ToListAsync();
        }
        // ds tt bị huy
        public async Task<List<AdminTransactionDTO>> GetCancelledPaymentsAsync()
        {
            return await _context.Payments
                .Include(p => p.Booking)
                    .ThenInclude(b => b.User)
                .Where(p => p.Status == 3 && p.Booking.Status == 4)
                .OrderByDescending(p => p.UpdatedAt)
                .Select(p => new AdminTransactionDTO
                {
                    Id = p.Id,
                    Amount = p.TotalAmount,
                    TransactionCode = p.TransactionCode,
                    TypeName = "Thanh toán bị hủy",
                    Description = p.Booking.CustomerFullName,
                    TransactionDate = p.UpdatedAt ?? DateTime.Now,
                    BookingCode = p.Booking.BookingCode,
                    BusinessName = p.Booking.Details
                        .Select(d => d.ServiceOption.Service.BusinessProfile.BusinessName)
                        .FirstOrDefault(),
                    ServiceOptionName = p.Booking.Details
                        .Select(d => d.ServiceOption.Name)
                        .FirstOrDefault(),
                    ServiceName = p.Booking.Details
                        .Select(d => d.ServiceOption.Service.Name)
                        .FirstOrDefault(),
                })
                .ToListAsync();
        }
        // ds da quyet toan 
        public async Task<List<AdminTransactionDTO>> GetSettledBusinessesAsync()
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .Where(p => p.Booking.Status == 3 && p.Booking.PaymentStatus == 2)
                .OrderByDescending(p => p.UpdatedAt)
                .Select(p => new AdminTransactionDTO
                {
                    Id = p.Id,
                    Amount = p.BusinessAmount,
                    TransactionCode = p.TransactionCode,
                    TypeName = "Đã quyết toán doanh nghiệp",
                    Description = $"Đã chuyển khoản cho doanh nghiệp",
                    TransactionDate = p.UpdatedAt ?? DateTime.Now,
                    BookingCode = p.Booking.BookingCode,
                    BusinessName = p.Booking.Details
                        .Select(d => d.ServiceOption.Service.BusinessProfile.BusinessName)
                        .FirstOrDefault(),
                    ServiceOptionName = p.Booking.Details
                        .Select(d => d.ServiceOption.Name)
                        .FirstOrDefault(),
                    ServiceName = p.Booking.Details
                        .Select(d => d.ServiceOption.Service.Name)
                        .FirstOrDefault(),
                })
                .ToListAsync();
        }

    }
}
    
