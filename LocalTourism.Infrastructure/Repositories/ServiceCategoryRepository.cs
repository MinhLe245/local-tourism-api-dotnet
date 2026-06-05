using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Operators;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Infrastructure.Repositories
{
    public class ServiceCategoryRepository : IServiceCategoryRepository
    {
        private readonly AppDbContext _context;
        public ServiceCategoryRepository(AppDbContext context)
        {
            _context = context;
        }
        // lay tat ca loai 
        public async Task<IEnumerable<ServiceCategory>> GetAllAsync()
        {
            return await _context.ServiceCategories.ToListAsync();
        }
        //lay theo id
        public async Task<ServiceCategory?> GetByIdAsync(int id)
        {
            return await _context.ServiceCategories.FindAsync(id);
        }
        // them moi 
        public async Task AddAsync(ServiceCategory serviceCategory)
        {
            await _context.ServiceCategories.AddAsync(serviceCategory);
        }
        // xoa 
        public async Task DeleteAsync(ServiceCategory serviceCategory)
        {
            _context.ServiceCategories.Remove(serviceCategory);
        }
        // sua 
        public async Task UpdateAsync(ServiceCategory serviceCategory)
        {
            _context.ServiceCategories.Update(serviceCategory);
        }

    }
}
