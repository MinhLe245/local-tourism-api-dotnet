using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.Interfaces
{
    public interface IServiceRepository
    {
        Task<IEnumerable<Service>> GetAllAsync(bool includeDeleted = false);
        Task<Service?> GetByIdAsync(int id);
        Task<IEnumerable<Service>> SearchAsync(string? key, string? type);
        Task<IEnumerable<Service>> GetByBusinessIdAsync(int businessId);
        Task<IEnumerable<Service>> GetAllIsActiveAsync(bool includeDeleted = false);
        Task<IEnumerable<Service>> GetByBusinessIdPendingAsync(int businessId);
        Task<Service?> GetByIdWithCategoryAsync(int serviceId);
        Task UpdateStatusSpendingAsync(int id);
        Task AddAsync(Service service);
        Task UpdateAsync(Service service);
        Task SoftDeleteAsync(int id);
        Task RejectServiceAsync(int id);
        Task AddUpdateRequestAsync(ServiceUpdateRequest request);
        Task<IEnumerable<ServiceUpdateRequest>> GetPendingUpdateRequestsAsync();
        Task ApproveUpdateRequestAsync(int requestId, int adminId);
        Task RejectUpdateRequestAsync(int requestId, int adminId);
        Task<IEnumerable<ServiceUpdateRequest>> GetPendingUpdateRequestsByBusinessAsync(int businessId);
        Task RejectServiceByBusinessAsync(int serviceId, int businessId);
        Task RejectUpdateRequestByBusinessAsync(int requestId, int businessId);
        Task<bool> HasActiveOrUpcomingBookingsAsync(int serviceId);
        Task<IEnumerable<Service>> GetRejectedServicesAsync(bool includeDeleted = false);
        Task<IEnumerable<Service>> GetRejectedServicesByBusinessIdAsync(int businessId, bool includeDeleted = false);

    }
}
