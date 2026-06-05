using LocalTourism.Domain.DTOs.Admin;

namespace LocalTourism.Domain.Interfaces
{
    public interface IRevenueStatisticsRepository
    {
        Task<DashboardSummaryDto> GetDashboardSummaryAsync();

        Task<IEnumerable<RevenueByPeriodDto>> GetRevenueByDayAsync(int year, int month);

        Task<IEnumerable<RevenueByPeriodDto>> GetRevenueByMonthAsync(int year);

        Task<IEnumerable<RevenueByPeriodDto>> GetRevenueByYearAsync(int lastNYears = 5);

        Task<IEnumerable<TopBusinessDto>> GetTopBusinessByRevenueAsync(
            int year,
            int? month = null,
            int top = 3);

        Task<IEnumerable<TopBusinessDto>> GetTopBusinessByBookingAsync(
            int year,
            int? month = null,
            int top = 3);

        Task<IEnumerable<RevenueByServiceCategoryDto>> GetRevenueByCategoryAsync(
            int year,
            int? month = null);
    }
}