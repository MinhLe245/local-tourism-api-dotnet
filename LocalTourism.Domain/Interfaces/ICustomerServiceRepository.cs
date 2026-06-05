using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.Interfaces
{
    public interface ICustomerServiceRepository
    {
        Task<IEnumerable<Service>> GetAllAccommodationServicesAsync();
        Task<IEnumerable<Service>> GetAllInformationServicesAsync();
        Task<IEnumerable<Service>> GetAllServicesAsync(string? type, string? location, string? search);
        Task<Service?> GetServiceDetailAsync(int id);
    }
}
