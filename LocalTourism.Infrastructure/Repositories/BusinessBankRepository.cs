using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class BusinessBankRepository : IBusinessBankRepository
    {
        private readonly AppDbContext _context;

        public BusinessBankRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BusinessBank?> GetByBusinessIdAsync(int businessId)
        {
            return await _context.BusinessBanks
                .Include(x => x.BusinessProfile)
                .FirstOrDefaultAsync(x => x.BusinessId == businessId);
        }

        public async Task<BusinessBank> CreateAsync(BusinessBank bank)
        {
            await _context.BusinessBanks.AddAsync(bank);
            return bank;
        }

        public Task UpdateAsync(BusinessBank bank)
        {
            _context.BusinessBanks.Update(bank);
            return Task.CompletedTask;
        }
    }
}