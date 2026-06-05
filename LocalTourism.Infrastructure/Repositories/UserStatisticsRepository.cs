using LocalTourism.Domain.DTOs.Admin;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static LocalTourism.Domain.DTOs.Admin.UserStatisticsDTO;

namespace LocalTourism.Infrastructure.Repositories
{
    public class UserStatisticsRepository : IUserStatisticsRepository
    {
        private readonly AppDbContext _context;

        public UserStatisticsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserStatisticsDto> GetUserStatisticsAsync(int? year = null)
        {
            var now = DateTime.Now;
            var selectedYear = year ?? now.Year;

            var monthStart = new DateTime(now.Year, now.Month, 1);
            var nextMonthStart = monthStart.AddMonths(1);

            const byte CUSTOMER_ROLE = 3;
            const byte BUSINESS_ROLE = 2;

            var customerQuery = _context.Users
                .Where(u => u.Role == CUSTOMER_ROLE);

            var businessQuery = _context.Users
                .Where(u => u.Role == BUSINESS_ROLE);

            var customerStats = new UserGroupStatisticsDto
            {
                RoleName = "Customer",
                TotalUsers = await customerQuery.CountAsync(),
                NewUsersThisMonth = await customerQuery.CountAsync(u =>
                    !u.IsDeleted &&
                    u.CreatedAt >= monthStart &&
                    u.CreatedAt < nextMonthStart),
                ActiveUsers = await customerQuery.CountAsync(u =>
                    u.IsActive && !u.IsDeleted),
                InactiveUsers = await customerQuery.CountAsync(u =>
                    !u.IsActive || u.IsDeleted)
            };

            var businessStats = new UserGroupStatisticsDto
            {
                RoleName = "Business",
                TotalUsers = await businessQuery.CountAsync(),
                NewUsersThisMonth = await businessQuery.CountAsync(u =>
                    !u.IsDeleted &&
                    u.CreatedAt >= monthStart &&
                    u.CreatedAt < nextMonthStart),
                ActiveUsers = await businessQuery.CountAsync(u =>
                    u.IsActive && !u.IsDeleted),
                InactiveUsers = await businessQuery.CountAsync(u =>
                    !u.IsActive || u.IsDeleted)
            };

            var overviewChart = new List<UserStatisticsChartDto>
            {
                new UserStatisticsChartDto
                {
                    Label = "Tổng người dùng",
                    Customer = customerStats.TotalUsers,
                    Business = businessStats.TotalUsers
                },
                new UserStatisticsChartDto
                {
                    Label = "Người dùng mới",
                    Customer = customerStats.NewUsersThisMonth,
                    Business = businessStats.NewUsersThisMonth
                },
                new UserStatisticsChartDto
                {
                    Label = "Đang hoạt động",
                    Customer = customerStats.ActiveUsers,
                    Business = businessStats.ActiveUsers
                },
                new UserStatisticsChartDto
                {
                    Label = "Không hoạt động",
                    Customer = customerStats.InactiveUsers,
                    Business = businessStats.InactiveUsers
                }
            };

            var monthlyRaw = await _context.Users
                .Where(u =>
                    !u.IsDeleted &&
                    u.CreatedAt.Year == selectedYear &&
                    (u.Role == CUSTOMER_ROLE || u.Role == BUSINESS_ROLE))
                .GroupBy(u => new { u.CreatedAt.Month, u.Role })
                .Select(g => new
                {
                    g.Key.Month,
                    g.Key.Role,
                    Count = g.Count()
                })
                .ToListAsync();

            var monthlyRegistrations = Enumerable.Range(1, 12)
                .Select(m => new UserMonthlyRegistrationDto
                {
                    Month = m,
                    Label = $"T{m}",
                    Customer = monthlyRaw
                        .Where(x => x.Month == m && x.Role == CUSTOMER_ROLE)
                        .Sum(x => x.Count),
                    Business = monthlyRaw
                        .Where(x => x.Month == m && x.Role == BUSINESS_ROLE)
                        .Sum(x => x.Count)
                })
                .ToList();

            return new UserStatisticsDto
            {
                Customer = customerStats,
                Business = businessStats,
                OverviewChart = overviewChart,
                MonthlyRegistrations = monthlyRegistrations
            };
        }
    }
}