using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class CustomerServiceRepository : ICustomerServiceRepository
    {
        private readonly AppDbContext _context;

        public CustomerServiceRepository(AppDbContext context)
        {
            _context = context;
        }
        // lấy tất cả dịch vụ lưu trú cho customer
        public async Task<IEnumerable<Service>> GetAllAccommodationServicesAsync()
        {
            return await _context.Services
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceOptions)
                .Include(s => s.ServiceCategory)
                .Where(s => s.Status == 1 && !s.IsDeleted && s.ServiceCategory.IsBookingEnabled == true)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }
        // dich vu thong tin 
        public async Task<IEnumerable<Service>> GetAllInformationServicesAsync()
        {
            return await _context.Services
                .Include(c => c.ServiceCategory)
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceOptions)
                .Where(s => s.Status == 1 && !s.IsDeleted && s.ServiceCategory.IsBookingEnabled == false) 
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }


        // có lọc 
        public async Task<IEnumerable<Service>> GetAllServicesAsync(string? type, string? location, string? search)
        {
            var query = _context.Services
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceOptions)
                .Include(s => s.ServiceCategory)
                .Where(s => s.Status == 1 && !s.IsDeleted)
                .AsQueryable();

            // Lọc loại dịch vụ: nhận cả id hoặc tên
            if (!string.IsNullOrWhiteSpace(type) &&
                !type.Equals("Tất cả", StringComparison.OrdinalIgnoreCase))
            {
                if (int.TryParse(type, out int categoryId))
                {
                    query = query.Where(s => s.ServiceCategoryId == categoryId);
                }
                else
                {
                    query = query.Where(s =>
                        EF.Functions.Collate(s.ServiceCategory.CategoryName, "SQL_Latin1_General_CP1_CI_AI")
                            .Contains(type));
                }
            }

            // Lọc địa điểm rộng hơn: Huế vẫn tìm được Hue
            if (!string.IsNullOrWhiteSpace(location))
            {
                var key = location.Trim()
                    .Replace("TP. ", "")
                    .Replace("TP ", "")
                    .Replace("Thành phố ", "")
                    .Replace("Tỉnh ", "");

                query = query.Where(s =>
                    EF.Functions.Collate(s.Address, "SQL_Latin1_General_CP1_CI_AI").Contains(key) 
                );
            }

            // Tìm kiếm tên dịch vụ rộng hơn
            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim();

                query = query.Where(s =>
                    EF.Functions.Collate(s.Name, "SQL_Latin1_General_CP1_CI_AI").Contains(keyword) ||
                    EF.Functions.Collate(s.Address, "SQL_Latin1_General_CP1_CI_AI").Contains(keyword) 
                );
            }

            return await query
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<Service?> GetServiceDetailAsync(int id)
        {
            return await _context.Services
                .Include(s => s.BusinessProfile)
                .Include(s => s.ServiceOptions)
                .Include(s => s.ServiceCategory)
                .FirstOrDefaultAsync(s => s.Id == id && s.Status == 1 && !s.IsDeleted);
        }
    }
}