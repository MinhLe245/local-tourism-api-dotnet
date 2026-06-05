using LocalTourism.Domain.DTOs.Admin;

namespace LocalTourism.Application.Interfaces.Repositories
{
    public interface IAdminBookingRepository
    {
        Task<AdminBookingStatisticDTO> GetStatisticsAsync();

        Task<object> GetBookingsAsync(
            int pageNumber,
            int pageSize,
            byte? status,
            string? keyword
        );

        Task<AdminBookingListDTO?> GetBookingByIdAsync(int id);
    }
}