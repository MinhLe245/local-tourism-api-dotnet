using LocalTourism.Domain.DTOs.Admin;
using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Interfaces
{
    public interface IAdminWalletRepository 
    {
        Task<AdminWalletDTO> GetAdminWalletAsync();
        Task<List<PayoutEligibleDTO>> GetEligiblePayoutsAsync();
        Task<List<AdminTransactionDTO>> GetAllSuccessfulPaymentsAsync();
        Task<bool> ConfirmPayoutAsync(int bookingId);
        Task<List<AdminTransactionDTO>> GetTransactionsHistoryAsync(byte? type);
        Task<List<CommissionReportDTO>> GetCommissionReportAsync();
        Task<List<AdminTransactionDTO>> GetCancelledPaymentsAsync();
        Task<List<AdminTransactionDTO>> GetSettledBusinessesAsync();



    }
}
