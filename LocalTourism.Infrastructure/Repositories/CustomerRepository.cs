using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LocalTourism.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        // Lấy thông tin User kèm Profile (Trả về Entity)
        public async Task<List<User>> GetUsersAsync()
        {
            return await _context.Users
                .Include(u => u.CustomerProfile) // Quan trọng: Phải có Include để lấy bảng 1-1
                .Where(u => u.Role == 3)        // Lọc Role khách hàng
                .AsNoTracking()
                .ToListAsync();
        }

        // Cập nhật trạng thái bật/tắt
        public async Task<bool> ToggleStatusAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            // Đảo ngược trạng thái
            user.IsActive = !user.IsActive;

            // Lưu xuống Database
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task AddAsync(CustomerProfile entity)
        {
            // Thêm vào DbSet CustomerProfiles trong DbContext
            await _context.CustomersProfiles!.AddAsync(entity);
            
            // LƯU Ý: Không gọi SaveChanges() ở đây vì UnitOfWork.CompleteAsync() sẽ lo.
        }
    }
}