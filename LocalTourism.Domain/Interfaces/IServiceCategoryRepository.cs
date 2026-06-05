using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Interfaces
{
    public interface IServiceCategoryRepository
    {
        Task<IEnumerable<ServiceCategory>> GetAllAsync();
        Task<ServiceCategory?> GetByIdAsync(int id);
        Task AddAsync(ServiceCategory serviceCategory);
        Task DeleteAsync(ServiceCategory serviceCategory);
        Task UpdateAsync(ServiceCategory serviceCategory);
    }
}
