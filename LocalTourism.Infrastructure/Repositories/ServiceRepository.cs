using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using LocalTourism.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly AppDbContext _context;

        public ServiceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Service>> GetAllAsync(bool includeDeleted = false)
        {
            return await _context.Services
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceCategory)
                .Where(s => includeDeleted || !s.IsDeleted)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<IEnumerable<Service>> GetAllIsActiveAsync(bool includeDeleted = false)
        {
            return await _context.Services
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceCategory)
                .Where(s => (includeDeleted || !s.IsDeleted) && s.Status == 0)
                .OrderByDescending(s => s.Id)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Service?> GetByIdAsync(int id)
        {
            return await _context.Services
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceCategory)
                .Include(s => s.ServiceOptions)
                .Include(s => s.ServiceReviews)
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
        }


        public async Task<IEnumerable<Service>> SearchAsync(string? key, string? type)
        {
            var query = _context.Services
                .Include(s => s.BusinessProfile)
                .Where(s => !s.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(key))
            {

                query = query.Where(s => s.Name.Contains(key) || s.Address.Contains(key));
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                query = query.Where(s => s.ServiceCategory.CategoryName == type);
            }

            return await query.AsNoTracking().ToListAsync();
        }


        // Trong ServiceRepository.cs
        public async Task<IEnumerable<Service>> GetByBusinessIdAsync(int businessId)
        {
            return await _context.Services
                .Where(s => s.BusinessId == businessId && s.Status == 1 && !s.IsDeleted)
                .Include(s => s.ServiceCategory)
                .ToListAsync();
        }
        public async Task<IEnumerable<Service>> GetByBusinessIdPendingAsync(int businessId)
        {
            return await _context.Services
                .Where(s => s.BusinessId == businessId && s.Status == 0 && !s.IsDeleted)
                .AsNoTracking()
                .ToListAsync();
        }


        public async Task AddAsync(Service service)
        {
            service.Status = 0;

            await _context.Services.AddAsync(service);
        }


        public async Task UpdateAsync(Service service)
        {
            _context.Entry(service).State = EntityState.Modified;
            _context.Services.Update(service);
        }


        public async Task SoftDeleteAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                service.IsDeleted = true;

                _context.Services.Update(service);
            }
        }
        // duyet cua admin 
        public async Task UpdateStatusSpendingAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                service.Status = 1;
                _context.Services.Update(service);
            }
        }
        //lay theo category id
        public async Task<Service?> GetByIdWithCategoryAsync(int serviceId)
        {
            return await _context.Services
                .Include(s => s.ServiceCategory)
                .FirstOrDefaultAsync(s => s.Id == serviceId && !s.IsDeleted);
        }
    
    // Từ chối dịch vụ mới
        public async Task RejectServiceAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                service.Status = 2; // Từ chối
                _context.Services.Update(service);
            }
        }

        // Tạo yêu cầu cập nhật dịch vụ
        public async Task AddUpdateRequestAsync(ServiceUpdateRequest request)
        {
            request.Status = 0;
            request.CreatedAt = DateTime.Now;

            await _context.ServiceUpdateRequests.AddAsync(request);
        }

        // Lấy danh sách yêu cầu cập nhật đang chờ duyệt
        public async Task<IEnumerable<ServiceUpdateRequest>> GetPendingUpdateRequestsAsync()
        {
            return await _context.ServiceUpdateRequests
                .Include(x => x.Service)
                .Include(x => x.Service.BusinessProfile)
                .Where(x => x.Status == 0)
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        // Duyệt yêu cầu cập nhật
        public async Task ApproveUpdateRequestAsync(int requestId, int adminId)
        {
            var request = await _context.ServiceUpdateRequests
                .Include(x => x.Service)
                .FirstOrDefaultAsync(x => x.Id == requestId && x.Status == 0);

            if (request == null)
                return;

            request.Service.Name = request.Name;
            request.Service.Description = request.Description;
            request.Service.Address = request.Address;
            request.Service.VideoUrl = request.ImageUrl;

            request.Status = 1;
            request.ReviewedAt = DateTime.Now;
            request.ReviewedBy = adminId;

            _context.ServiceUpdateRequests.Update(request);
            _context.Services.Update(request.Service);
        }

        // Từ chối yêu cầu cập nhật
        public async Task RejectUpdateRequestAsync(int requestId, int adminId)
        {
            var request = await _context.ServiceUpdateRequests
                .FirstOrDefaultAsync(x => x.Id == requestId && x.Status == 0);

            if (request == null)
                return;

            request.Status = 2;
            request.ReviewedAt = DateTime.Now;
            request.ReviewedBy = adminId;

            _context.ServiceUpdateRequests.Update(request);
        }
        public async Task<IEnumerable<ServiceUpdateRequest>> GetPendingUpdateRequestsByBusinessAsync(int businessId)
        {
            return await _context.ServiceUpdateRequests
                .Include(x => x.Service)
                .ThenInclude(s => s.ServiceCategory)
                .Include(x => x.Service.BusinessProfile)
                .Where(x => x.BusinessId == businessId && x.Status == 0)
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task RejectServiceByBusinessAsync(int serviceId, int businessId)
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s =>
                    s.Id == serviceId &&
                    s.BusinessId == businessId &&
                    s.Status == 0 &&
                    !s.IsDeleted);

            if (service == null)
                throw new KeyNotFoundException("Không tìm thấy dịch vụ chờ duyệt của business này.");

            service.Status = 2;
            _context.Services.Update(service);
        }

        public async Task RejectUpdateRequestByBusinessAsync(int requestId, int businessId)
        {
            var request = await _context.ServiceUpdateRequests
                .FirstOrDefaultAsync(x =>
                    x.Id == requestId &&
                    x.BusinessId == businessId &&
                    x.Status == 0);

            if (request == null)
                throw new KeyNotFoundException("Không tìm thấy yêu cầu cập nhật chờ duyệt của business này.");

            request.Status = 2;
            request.ReviewedAt = DateTime.Now;

            _context.ServiceUpdateRequests.Update(request);
        }

        public async Task<bool> HasActiveOrUpcomingBookingsAsync(int serviceId)
        {
            return await _context.BookingDetails
                .Include(x => x.Booking)
                .Include(x => x.ServiceOption)
                .AnyAsync(x =>
                    x.ServiceOption.ServiceId == serviceId &&
                    x.Booking.Status != 3 &&
                    x.Booking.Status != 4);
        }

        public async Task<IEnumerable<Service>> GetRejectedServicesAsync(bool includeDeleted = false)
        {
            return await _context.Services
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceCategory)
                .Where(s => (includeDeleted || !s.IsDeleted) && s.Status == 2)
                .OrderByDescending(s => s.Id)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<IEnumerable<Service>> GetRejectedServicesByBusinessIdAsync(
            int businessId,
            bool includeDeleted = false)
        {
            return await _context.Services
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceCategory)
                .Where(s =>
                    s.BusinessId == businessId &&
                    s.Status == 2 &&
                    (includeDeleted || !s.IsDeleted))
                .OrderByDescending(s => s.Id)
                .AsNoTracking()
                .ToListAsync();
        }

    }
}