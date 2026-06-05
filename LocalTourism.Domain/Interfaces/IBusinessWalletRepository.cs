using LocalTourism.Domain.Entities;

namespace LocalTourism.Domain.Interfaces
{
    public interface IBusinessWalletRepository
    {
        Task<BussinessWallet?> GetByBusinessIdAsync(int businessId);
        Task<BussinessWallet> CreateAsync(BussinessWallet wallet);
        Task UpdateAsync(BussinessWallet wallet);
    }
}