using LocalTourism.Domain.DTOs.Service;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LocalTourism.Infrastructure.Repositories
{
    public class ServiceManagementRepository : IServiceManagementRepository
    {
        private readonly AppDbContext _context;

        public ServiceManagementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BusinessServiceManagementDTO>> GetAllBusinessStatsAsync()
        {
            return await _context.BusinessProfiles
                .Include(b => b.BussinessWallets)
                .Include(b => b.Services)
                    .ThenInclude(s => s.ServiceOptions)
                .Include(b => b.Services)
                    .ThenInclude(s => s.ServiceReviews)
                .Select(b => new BusinessServiceManagementDTO
                {
                    BusinessId = b.Id,
                    BusinessName = b.BusinessName,
                    Avatar = b.BusinessAvatar,

                    TotalServices = b.Services
                        .Where(s => !s.IsDeleted)
                        .Count(),

                    TotalOptions = b.Services
                        .Where(s => !s.IsDeleted)
                        .SelectMany(s => s.ServiceOptions)
                        .Where(o => !o.IsDeleted)
                        .Count(),

                    TotalRevenue = b.BussinessWallets != null
                        ? b.BussinessWallets.TotalRevenue
                        : 0,

                    CommissionRate = b.BussinessWallets != null
                        ? b.BussinessWallets.Commission
                        : 10,

                    AverageRating = b.Services
                        .Where(s => !s.IsDeleted)
                        .SelectMany(s => s.ServiceReviews)
                        .Any()
                            ? b.Services
                                .Where(s => !s.IsDeleted)
                                .SelectMany(s => s.ServiceReviews)
                                .Average(r => r.Rating)
                            : 0
                })
                .OrderByDescending(x => x.TotalRevenue)
                .ToListAsync();
        }

        public async Task<BusinessServiceDetailDTO> GetBusinessServiceDetailAsync(int businessId)
        {
            var business = await _context.BusinessProfiles
                .Include(b => b.Services)
                    .ThenInclude(s => s.ServiceCategory)
                .Include(b => b.Services)
                    .ThenInclude(s => s.ServiceOptions)
                .FirstOrDefaultAsync(b => b.Id == businessId);

            if (business == null) return null!;

            return new BusinessServiceDetailDTO
            {
                BusinessId = business.Id,
                BusinessName = business.BusinessName,

                Services = business.Services
                    .Where(s => !s.IsDeleted)
                    .Select(s => new ServiceItemDTO
                    {
                        ServiceId = s.Id,
                        Name = s.Name,

                        Type = s.ServiceCategory != null
                            ? s.ServiceCategory.CategoryName
                            : "Chưa phân loại",

                        Status = s.Status == 1,

                        Options = s.ServiceOptions == null
                            ? new List<OptionItemDTO>()
                            : s.ServiceOptions.Select(o => new OptionItemDTO
                            {
                                OptionId = o.Id,
                                Name = o.Name,
                                Price = o.Price,
                                IsActive = !o.IsDeleted
                            }).ToList()
                    })
                    .ToList()
            };
        }

        public async Task<bool> ToggleServiceStatusAsync(int serviceId)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null || service.IsDeleted) return false;

            service.Status = service.Status == 2 ? (byte)0 : (byte)1;

            return true;
        }

        public async Task<bool> ToggleOptionStatusAsync(int optionId)
        {
            var option = await _context.ServiceOptions.FindAsync(optionId);
            if (option == null) return false;

            option.IsDeleted = !option.IsDeleted;

            return true;
        }

        public async Task<List<OptionItemDTO>> GetOptionsByServiceIdAsync(int serviceId)
        {
            return await _context.ServiceOptions
                .Where(o => o.ServiceId == serviceId && !o.IsDeleted)
                .Select(o => new OptionItemDTO
                {
                    OptionId = o.Id,
                    Name = o.Name,
                    Price = o.Price,
                    IsActive = !o.IsDeleted
                })
                .ToListAsync();
        }

        public async Task<bool> SoftDeleteServiceAsync(int serviceId)
        {
            var service = await _context.Services
                .Include(s => s.ServiceOptions)
                .FirstOrDefaultAsync(s => s.Id == serviceId);

            if (service == null || service.IsDeleted) return false;

            service.IsDeleted = true;

            if (service.ServiceOptions != null)
            {
                foreach (var option in service.ServiceOptions)
                {
                    option.IsDeleted = true;
                }
            }

            return true;
        }

        public async Task<List<BlockedServiceDTO>> GetBlockedServicesAsync()
        {
            return await _context.Services
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceCategory)
                .Include(s => s.ServiceOptions)
                .Where(s => s.IsDeleted == true)
                .Select(s => new BlockedServiceDTO
                {
                    ServiceId = s.Id,
                    ServiceName = s.Name,

                    BusinessId = s.BusinessProfile != null ? s.BusinessProfile.Id : 0,
                    BusinessName = s.BusinessProfile != null
                        ? s.BusinessProfile.BusinessName
                        : "Không xác định",

                    CategoryName = s.ServiceCategory != null
                        ? s.ServiceCategory.CategoryName
                        : "Chưa phân loại",

                    Status = s.Status,
                    IsDeleted = s.IsDeleted,

                    TotalOptions = s.ServiceOptions != null
                        ? s.ServiceOptions.Count
                        : 0
                })
                .OrderByDescending(x => x.ServiceId)
                .ToListAsync();
        }

        public async Task<bool> UnlockServiceAsync(int serviceId)
        {
            var service = await _context.Services
                .Include(s => s.ServiceOptions)
                .FirstOrDefaultAsync(s => s.Id == serviceId);

            if (service == null) return false;

            service.IsDeleted = false;
            service.Status = 1;

            if (service.ServiceOptions != null)
            {
                foreach (var option in service.ServiceOptions)
                {
                    option.IsDeleted = false;
                }
            }

            return true;
        }
        public async Task<List<BlockedServiceDTO>> GetRejectedServicesAsync()
        {
            return await _context.Services
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceCategory)
                .Include(s => s.ServiceOptions)
                .Where(s => !s.IsDeleted && s.Status == 2)
                .Select(s => new BlockedServiceDTO
                {
                    ServiceId = s.Id,
                    ServiceName = s.Name,

                    BusinessId = s.BusinessProfile != null ? s.BusinessProfile.Id : 0,
                    BusinessName = s.BusinessProfile != null
                        ? s.BusinessProfile.BusinessName
                        : "Không xác định",

                    CategoryName = s.ServiceCategory != null
                        ? s.ServiceCategory.CategoryName
                        : "Chưa phân loại",

                    Status = s.Status,
                    IsDeleted = s.IsDeleted,

                    TotalOptions = s.ServiceOptions != null
                        ? s.ServiceOptions.Count
                        : 0
                })
                .OrderByDescending(x => x.ServiceId)
                .ToListAsync();
        }
        public async Task<List<object>> GetRejectedUpdateRequestsAsync()
        {
            return await _context.ServiceUpdateRequests
                .Include(x => x.Service)
                    .ThenInclude(s => s.BusinessProfile)
                .Where(x => x.Status == 2)
                .OrderByDescending(x => x.ReviewedAt ?? x.CreatedAt)
                .Select(x => new
                {
                    x.Id,
                    x.ServiceId,
                    x.BusinessId,

                    BusinessName = x.Service.BusinessProfile != null
                        ? x.Service.BusinessProfile.BusinessName
                        : "Không xác định",

                    x.Name,
                    x.Address,
                    x.Description,
                    x.ImageUrl,
                    x.VideoUrl,
                    x.PaymentMethod,
                    x.Status,
                    x.CreatedAt,
                    x.ReviewedAt,
                    x.ReviewedBy
                })
                .Cast<object>()
                .ToListAsync();
        }
        public async Task<List<object>> GetPendingUpdateRequestsAsync()
        {
            return await _context.ServiceUpdateRequests
                .Include(x => x.Service)
                    .ThenInclude(s => s.BusinessProfile)
                .Where(x => x.Status == 0)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    x.Id,
                    x.ServiceId,
                    x.BusinessId,

                    BusinessName = x.Service.BusinessProfile != null
                        ? x.Service.BusinessProfile.BusinessName
                        : "Không xác định",

                    x.Name,
                    x.Address,
                    x.Description,
                    x.ImageUrl,
                    x.VideoUrl,
                    x.PaymentMethod,
                    x.Status,
                    x.CreatedAt,
                    x.ReviewedAt,
                    x.ReviewedBy
                })
                .Cast<object>()
                .ToListAsync();
        }
        public async Task<bool> RestoreRejectedServiceAsync(int serviceId)
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == serviceId && !s.IsDeleted && s.Status == 2);

            if (service == null) return false;

            service.Status = 0;

            return true;
        }
        public async Task<bool> ApproveUpdateRequestAsync(int requestId, int adminId)
        {
            var request = await _context.ServiceUpdateRequests
                .Include(x => x.Service)
                .FirstOrDefaultAsync(x => x.Id == requestId && x.Status == 0);

            if (request == null || request.Service == null)
                return false;

            request.Service.Name = request.Name;
            request.Service.Description = request.Description;
            request.Service.Address = request.Address;

            if (!string.IsNullOrWhiteSpace(request.ImageUrl))
                request.Service.Image = request.ImageUrl;

            if (!string.IsNullOrWhiteSpace(request.VideoUrl))
                request.Service.VideoUrl = request.VideoUrl;

            request.Service.PaymentMethod = request.PaymentMethod;

            request.Status = 1;
            request.ReviewedAt = DateTime.Now;
            request.ReviewedBy = adminId;

            return true;
        }
        public async Task<bool> RejectUpdateRequestAsync(int requestId, int adminId)
        {
            var request = await _context.ServiceUpdateRequests
                .FirstOrDefaultAsync(x => x.Id == requestId && x.Status == 0);

            if (request == null)
                return false;

            request.Status = 2;
            request.ReviewedAt = DateTime.Now;
            request.ReviewedBy = adminId;

            return true;
        }
    }
}