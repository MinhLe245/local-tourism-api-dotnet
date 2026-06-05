using LocalTourism.Domain.Entities;

namespace LocalTourism.Domain.Interfaces
{
    public interface IBusinessBankRepository
    {
        Task<BusinessBank?> GetByBusinessIdAsync(int businessId);
        Task<BusinessBank> CreateAsync(BusinessBank bank);
        Task UpdateAsync(BusinessBank bank);
    }
}