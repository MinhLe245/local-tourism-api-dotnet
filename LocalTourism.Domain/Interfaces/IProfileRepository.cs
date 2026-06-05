using LocalTourism.Domain.DTOs.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Interfaces
{
    public interface IProfileRepository 
    {
        Task<CustomerProfileResponse?> GetCustomerProfileAsync(int userId);
        Task<BusinessProfileResponse?> GetBusinessProfileAsync(int userId);
        Task<bool> UpdateCustomerProfileAsync(int userId, CustomerUpdateDTO model);
        Task<bool> UpdateBusinessProfileAsync(int userId, BusinessUpdateDTO model);




    }
}
