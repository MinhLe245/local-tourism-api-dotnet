using LocalTourism.Domain.DTOs.Profile;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly AppDbContext _context;

        public ProfileRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CustomerProfileResponse?> GetCustomerProfileAsync(int userId)
        {
            return await _context.CustomersProfiles
                .Where(cp => cp.UserId == userId)
                .Select(cp => new CustomerProfileResponse
                {
                    FullName = cp.FullName,
                    Gender = cp.Gender,
                    Avatar = cp.Avatar,
                    DateOfBirth = cp.DateOfBirth,
                    Address = cp.Address,
                    TotalPosts = _context.Posts.Count(p => p.UserId == userId),
                })
                .FirstOrDefaultAsync();
        }

        public async Task<BusinessProfileResponse?> GetBusinessProfileAsync(int userId)
        {
            return await _context.BusinessProfiles
                .Where(bp => bp.UserId == userId)
                .Select(bp => new BusinessProfileResponse
                {
                    BusinessName = bp.BusinessName,
                    Address = bp.Address,
                    Description = bp.Description,
                    BusinessAvatar = bp.BusinessAvatar,
                    TotalServices = bp.Services.Count,
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateCustomerProfileAsync(int userId, CustomerUpdateDTO model)
        {
            var profile = await _context.CustomersProfiles.FirstOrDefaultAsync(cp => cp.UserId == userId);
            if (profile == null) return false;

            profile.FullName = model.FullName;
            profile.Gender = model.Gender;
            profile.Address = model.Address;
            profile.DateOfBirth = model.DateOfBirth;
            if (!string.IsNullOrEmpty(model.Avatar)) profile.Avatar = model.Avatar;

            return true; // Không SaveChanges ở đây, UnitOfWork sẽ làm
        }

        public async Task<bool> UpdateBusinessProfileAsync(int userId, BusinessUpdateDTO model)
        {
            var profile = await _context.BusinessProfiles.FirstOrDefaultAsync(bp => bp.UserId == userId);
            if (profile == null) return false;

            // Chỉ cập nhật các trường được phép (không cho sửa BusinessName/TaxCode)
            profile.Address = model.Address ?? profile.Address;
            profile.Description = model.Description ?? profile.Description;
            profile.ImageGallery = model.ImageGallery ?? profile.ImageGallery;
            profile.Video = model.Video ?? profile.Video;

            if (!string.IsNullOrEmpty(model.BusinessAvatar))
                profile.BusinessAvatar = model.BusinessAvatar;

            return true;
        }
    }
}