using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.Interfaces
{
    public interface ICustomerRepository
    {
        Task<List<User>> GetUsersAsync();
        Task<bool> ToggleStatusAsync(int id);
        Task AddAsync(CustomerProfile entity);
    }
}
