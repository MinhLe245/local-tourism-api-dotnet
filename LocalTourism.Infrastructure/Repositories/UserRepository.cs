using Microsoft.EntityFrameworkCore;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using LocalTourism.Application.DTOs.Customer;

namespace LocalTourism.Infrastructure.Repositories
{
    public class UserRepository :IUserRepository
    {
        public readonly AppDbContext _context;
        public UserRepository (AppDbContext context)
        {
            _context = context;
        }
     
      //  tim user theo email
        public async Task<User?> GetByEmail(string email)
        { 
            return await _context.Users
                .Include(u=> u.BusinessProfile)
                .Include(u => u.CustomerProfile)
                .FirstOrDefaultAsync(u => u.Email == email);
        }
        // tim theo so dt
        public async Task<User?> GetByPhone (string phone)
        {
            return await _context.Users
                .FirstOrDefaultAsync(p => p.Phone == phone);
        }
        // them 
        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }
        // sua 
        public  void Update(User user)
        {
            _context.Users.Update(user);
        }
        // xoa 
        public void Delete(User user)
        {
            _context.Users.Remove(user);
        }
        // lay user theo id
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.CustomerProfile) 
                .Include(u => u.BusinessProfile)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

    }
}
