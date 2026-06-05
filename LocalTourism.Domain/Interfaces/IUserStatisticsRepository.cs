using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LocalTourism.Domain.DTOs.Admin.UserStatisticsDTO;

namespace LocalTourism.Domain.Interfaces
{
    public interface IUserStatisticsRepository
    {
        Task<UserStatisticsDto> GetUserStatisticsAsync(int? year = null);
    }
}
