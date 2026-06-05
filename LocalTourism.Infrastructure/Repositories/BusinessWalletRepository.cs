using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class BusinessWalletRepository : IBusinessWalletRepository
    {
        private readonly AppDbContext _context;

        public BusinessWalletRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BussinessWallet?> GetByBusinessIdAsync(int businessId)
        {
            return await _context.BussinessWallets
                .Include(x => x.BusinessProfile)
                .FirstOrDefaultAsync(x => x.BusinessId == businessId);
        }

        public async Task<BussinessWallet> CreateAsync(BussinessWallet wallet)
        {
            await _context.BussinessWallets.AddAsync(wallet);
            return wallet;
        }

        public async Task UpdateAsync(BussinessWallet wallet)
        {
            wallet.LastUpdate = DateTime.Now;
            _context.BussinessWallets.Update(wallet);
        }
    }
}