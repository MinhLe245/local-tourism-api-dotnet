using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.Interfaces
{
    public interface IServiceOptionRepository
    {
        Task<IEnumerable<ServiceOption>> GetByServiceIdAsync(int serviceId);
        Task<ServiceOption?> GetByIdAsync(int id);
        Task<Service?> GetByIdWithCategoryAsync(int serviveId);
        Task AddAsync(ServiceOption option);
        Task SoftDeleteAsync(int id);
        Task UpdateAsync(ServiceOption option);
    }
}
