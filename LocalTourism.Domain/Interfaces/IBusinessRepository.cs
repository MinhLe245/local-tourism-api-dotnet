using LocalTourism.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Interfaces
{
    public interface IBusinessRepository
    {
        Task<User> GetBusinessDetailAsync(int id);
        Task<List<User>> GetPendingBusinessesAsync();

        Task<List<User>> GetActiveBusinessesAsync();

        Task<bool> ApproveBusinessAsync(int id);
        Task<bool> RejectBusinessAsync(int id);

        Task AddAsync(User entity);
        Task AddProfileAsync(BusinessProfile profile);
        Task<List<User>> GetRejectedBusinessesAsync();
        Task<bool> SoftDeleteBusinessAsync(int id);
        Task<List<User>> GetLockedBusinessesAsync();
        Task<bool> RestoreBusinessAsync(int id);
    }
}