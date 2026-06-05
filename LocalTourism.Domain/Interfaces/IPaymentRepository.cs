using LocalTourism.Domain.Entities;

namespace LocalTourism.Domain.Interfaces
{
    public interface IPaymentRepository
    {
        Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(int userId);
        Task<Payment> GetPaymentByBookingIdAsync(int bookingId);
        Task<AdminWallet?> GetAdminWalletAsync();
        Task<BussinessWallet?> GetBusinessWalletByBizIdAsync(int businessId);
        Task<List<BussinessWallet>> GetWalletsWithPendingBalanceAsync();

        Task<Booking?> GetByBookingCodeAsync(string bookingCode);
        Task<Payment?> GetPaymentByTransactionCodeAsync(string code);


        Task CreatePaymentAsync(Payment payment);
        void UpdatePayment(Payment payment);
    }
}