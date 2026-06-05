using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
namespace LocalTourism.Domain.Interfaces
{
    public  interface IUserRepository
    {
        
            Task<User?> GetByEmail(string email);
            Task<User?> GetByPhone(string phone);
            Task AddAsync(User user);
            void Update(User user);
            void Delete(User user);
             Task<User?> GetByIdAsync(int id);


    }
}
