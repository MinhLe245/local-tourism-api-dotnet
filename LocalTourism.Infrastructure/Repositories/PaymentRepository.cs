using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(int userId)
        {
            return await _context.Payments
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.TransactionDate)
                .ToListAsync();
        }

        public async Task<Payment?> GetPaymentByBookingIdAsync(int bookingId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.BookingId == bookingId);
        }

        public async Task CreatePaymentAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
        }

        public void UpdatePayment(Payment payment)
        {
            _context.Payments.Update(payment);
        }
        public async Task<Payment?> GetPaymentByTransactionCodeAsync(string code)
        {
            return await _context.Payments.FirstOrDefaultAsync(p => p.TransactionCode == code);
        }

        public async Task<AdminWallet?> GetAdminWalletAsync()
        {
            return await _context.AdminWallets.Include(w => w.Transactions).FirstOrDefaultAsync();
        }

        public async Task<BussinessWallet?> GetBusinessWalletByBizIdAsync(int businessId)
        {
            return await _context.BussinessWallets.FirstOrDefaultAsync(w => w.BusinessId == businessId);
        }

        public async Task<List<BussinessWallet>> GetWalletsWithPendingBalanceAsync()
        {
            return await _context.BussinessWallets.Where(w => w.TotalRevenue > 0).ToListAsync();
        }
        public async Task<Booking?> GetByBookingCodeAsync(string bookingCode)
        {
            return await _context.Set<Booking>()
                .Include(b => b.Details) 
                .FirstOrDefaultAsync(b => b.BookingCode == bookingCode);
        }
        public IQueryable<Payment> Query()
        {
            return _context.Payments.AsQueryable();
        }

    }
}