using LocalTourism.Application.Interfaces;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class BusinessRepository : IBusinessRepository
    {
        private readonly AppDbContext _context;
        private readonly IMailService _mailService;

        public BusinessRepository(AppDbContext context, IMailService mailService)
        {
            _context = context;
            _mailService = mailService;
        }
        public async Task<User> GetBusinessDetailAsync(int id)
{
            
            return await _context.Users
        .Include(u => u.BusinessProfile) 
        .FirstOrDefaultAsync(u => u.Id == id && u.Role == 2);
}
        public async Task<List<User>> GetPendingBusinessesAsync()
        {
            return await _context.Users
                .Include(u => u.BusinessProfile)
                .Where(u => u.Role == 2 && u.Status == 0)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        // 2. Lấy danh sách doanh nghiệp HOẠT ĐỘNG (Cần Include bảng Profile)
        public async Task<List<User>> GetActiveBusinessesAsync()
        {
            return await _context.Users
                .Include(u => u.BusinessProfile) 
                .Where(u => u.Role == 2 && u.Status == 1 && !u.IsDeleted)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        // 3. Phê duyệt (Chỉ cập nhật bảng Users nên không cần Include)
        public async Task<bool> ApproveBusinessAsync(int id)
        {
            var user = await _context.Users
                .Include (u => u.BusinessProfile)
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == 2);
            if (user == null) return false;

            user.Status = 1;
            var success = await _context.SaveChangesAsync() > 0;
            if (success)
            {
                try
                {
                    string name = user.BusinessProfile?.BusinessName ?? "Quý đối tác";

                    await _mailService.SendBusinessApprovedEmailAsync(user.Email, name);

                    Console.WriteLine($">>> Hệ thống: Đã duyệt và gửi mail thành công cho {user.Email}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(">>> Lỗi gửi mail duyệt: " + ex.Message);
                }
            }

            return success;
        }

        // 4. Từ chối
        public async Task<bool> RejectBusinessAsync(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.Role == 2);
            if (user == null) return false;

            user.Status = 2;
            return await _context.SaveChangesAsync() > 0;
        }

        // 5. Thêm mới User (Logic thêm Profile nằm ở AuthService)
        public async Task AddAsync(User entity)
        {
            if (entity.CreatedAt == default)
                entity.CreatedAt = DateTime.UtcNow;

            entity.Role = 2;
            entity.Status = 0;

            await _context.Users.AddAsync(entity);
            // Lưu ý: Nếu dùng Unit of Work thì có thể bỏ SaveChanges ở đây
            await _context.SaveChangesAsync();
        }
        public async Task AddProfileAsync(BusinessProfile profile)
        {
            // Lưu vào đúng bảng Profile, không phải bảng User
            await _context.BusinessProfiles.AddAsync(profile);
        }
        public async Task<List<User>> GetRejectedBusinessesAsync()
        {
            return await _context.Users
                .Include(u => u.BusinessProfile)
                .Where(u => u.Role == 2 && u.Status == 2)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }
        public async Task<bool> SoftDeleteBusinessAsync(int id)
        {
            var business = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == 2);

            if (business == null)
                return false;

            business.IsDeleted = true;
            business.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<User>> GetLockedBusinessesAsync()
        {
            return await _context.Users
                .Include(u => u.BusinessProfile)
                .Where(u => u.Role == 2 && u.IsDeleted == true)
                .ToListAsync();
        }

        public async Task<bool> RestoreBusinessAsync(int id)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == 2 && u.IsDeleted == true);

            if (user == null) return false;

            user.Status = 1;
            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}