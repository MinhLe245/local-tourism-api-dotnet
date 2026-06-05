using LocalTourism.Domain.DTOs.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Interfaces
{
    public interface IServiceManagementRepository
    {
        Task<IEnumerable<BusinessServiceManagementDTO>> GetAllBusinessStatsAsync();

        Task<BusinessServiceDetailDTO> GetBusinessServiceDetailAsync(int businessId);

        Task<bool> ToggleServiceStatusAsync(int serviceId);

        Task<bool> ToggleOptionStatusAsync(int optionId);
        Task<List<OptionItemDTO>> GetOptionsByServiceIdAsync(int serviceId);
        Task<bool> SoftDeleteServiceAsync(int serviceId);
        Task<List<BlockedServiceDTO>> GetBlockedServicesAsync();
        Task<bool> UnlockServiceAsync(int serviceId);
        Task<List<BlockedServiceDTO>> GetRejectedServicesAsync();
        Task<List<object>> GetRejectedUpdateRequestsAsync();
        Task<List<object>> GetPendingUpdateRequestsAsync();
        Task<bool> RestoreRejectedServiceAsync(int serviceId);
        Task<bool> ApproveUpdateRequestAsync(int requestId, int adminId);
        Task<bool> RejectUpdateRequestAsync(int requestId, int adminId);
    }
}
