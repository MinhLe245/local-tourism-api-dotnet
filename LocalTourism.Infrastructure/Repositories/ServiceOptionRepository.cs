using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace LocalTourism.Infrastructure.Repositories
{
    public class ServiceOptionRepository : IServiceOptionRepository
    {
        private readonly AppDbContext _context;
        public ServiceOptionRepository(AppDbContext context)
        {
            _context = context;
        }
        // lay options thie service id 
        public async Task<IEnumerable<ServiceOption>>GetByServiceIdAsync(int serviceId)

        {
            return await _context.ServiceOptions
                .Where(s => s.ServiceId == serviceId && !s.IsDeleted)
                .AsNoTracking()
                .ToListAsync();

        }
        // lay option theo id
        public async Task<ServiceOption?> GetByIdAsync(int id)
        {
            return await _context.ServiceOptions
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
        }
        // them moi 
        public async Task AddAsync(ServiceOption option)
        {
            await _context.ServiceOptions.AddAsync(option);


        }
        // xoa mem 
        public async Task SoftDeleteAsync(int id)
        {
            var option = await _context.ServiceOptions.FindAsync(id);
            if (option != null)
            {
                option.IsDeleted = true;
                _context.ServiceOptions.Update(option);
            }
        }
        // update 
        public async Task UpdateAsync(ServiceOption option)
        {
            _context.ServiceOptions.Update(option);
        }
        // lay loai dich vu 
        public async Task<Service?> GetByIdWithCategoryAsync(int serviveId)
        {
            return await _context.Services
                .Include(s => s.ServiceCategory)
                .FirstOrDefaultAsync(s => s.Id == serviveId && !s.IsDeleted);
        }
    }
}
