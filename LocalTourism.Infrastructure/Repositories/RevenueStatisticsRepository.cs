using LocalTourism.Domain.DTOs.Admin;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Infrastructure.Repositories
{
    public class RevenueStatisticsRepository : IRevenueStatisticsRepository
    {
        private readonly AppDbContext _context;
        public RevenueStatisticsRepository(AppDbContext context)
        {
            _context = context;
        }

        // ─── Tổng quan dashboard ──────────────────────────────────────────────
        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            var today = DateTime.Today;
            var now = DateTime.Now;

            // Tất cả booking chưa xóa (không lọc status)
            var allBookings = _context.Bookings.Where(b => !b.IsDeleted);

            var thisMonthStart = new DateTime(now.Year, now.Month, 1);
            var lastMonthStart = thisMonthStart.AddMonths(-1);
            var lastMonthEnd = thisMonthStart.AddSeconds(-1);
            var thisYearStart = new DateTime(now.Year, 1, 1);
            var lastYearStart = new DateTime(now.Year - 1, 1, 1);
            var lastYearEnd = thisYearStart.AddSeconds(-1);

            // ── Doanh thu tổng ──
            var totalRevenueToday = await allBookings
                .Where(b => b.CreatedAt.Date == today)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            var totalRevenueThisMonth = await allBookings
                .Where(b => b.CreatedAt >= thisMonthStart)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            var totalRevenueLastMonth = await allBookings
                .Where(b => b.CreatedAt >= lastMonthStart && b.CreatedAt <= lastMonthEnd)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            var totalRevenueThisYear = await allBookings
                .Where(b => b.CreatedAt >= thisYearStart)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            var totalRevenueLastYear = await allBookings
                .Where(b => b.CreatedAt >= lastYearStart && b.CreatedAt <= lastYearEnd)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            // ── Số booking (không lọc status) ──
            var totalBookingsToday = await allBookings.CountAsync(b => b.CreatedAt.Date == today);
            var totalBookingsThisMonth = await allBookings.CountAsync(b => b.CreatedAt >= thisMonthStart);
            var totalBookingsThisYear = await allBookings.CountAsync(b => b.CreatedAt >= thisYearStart);

            // ── Online (PaymentMethod = 0) ──
            var revenueOnlineToday = await allBookings
                .Where(b => b.CreatedAt.Date == today && b.PaymentMethod == 0)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            var revenueOnlineThisMonth = await allBookings
                .Where(b => b.CreatedAt >= thisMonthStart && b.PaymentMethod == 0)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            var revenueOnlineThisYear = await allBookings
                .Where(b => b.CreatedAt >= thisYearStart && b.PaymentMethod == 0)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            // ── Offline / tiền mặt (PaymentMethod = 1) ──
            var revenueOfflineToday = await allBookings
                .Where(b => b.CreatedAt.Date == today && b.PaymentMethod == 1)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            var revenueOfflineThisMonth = await allBookings
                .Where(b => b.CreatedAt >= thisMonthStart && b.PaymentMethod == 1)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            var revenueOfflineThisYear = await allBookings
                .Where(b => b.CreatedAt >= thisYearStart && b.PaymentMethod == 1)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

            // ── Tăng trưởng ──
            decimal growthMonth = totalRevenueLastMonth == 0 ? 100 :
                Math.Round((totalRevenueThisMonth - totalRevenueLastMonth) / totalRevenueLastMonth * 100, 2);

            decimal growthYear = totalRevenueLastYear == 0 ? 100 :
                Math.Round((totalRevenueThisYear - totalRevenueLastYear) / totalRevenueLastYear * 100, 2);

            // ── Daily breakdown (ngày 1..31 tháng hiện tại) ──
            var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);

            var dailyRaw = await allBookings
                .Where(b => b.CreatedAt.Year == now.Year && b.CreatedAt.Month == now.Month)
                .GroupBy(b => b.CreatedAt.Day)
                .Select(g => new
                {
                    Day = g.Key,
                    TotalRevenue = g.Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOnline = g.Where(b => b.PaymentMethod == 0).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOffline = g.Where(b => b.PaymentMethod == 1).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    TotalBookings = g.Count()
                })
                .ToListAsync();

            var dailyBreakdown = Enumerable.Range(1, daysInMonth).Select(day =>
            {
                var found = dailyRaw.FirstOrDefault(d => d.Day == day);
                return new DailyRevenueDto
                {
                    Day = day,
                    Label = $"{now.Year}-{now.Month:D2}-{day:D2}",
                    TotalRevenue = found?.TotalRevenue ?? 0,
                    RevenueOnline = found?.RevenueOnline ?? 0,
                    RevenueOffline = found?.RevenueOffline ?? 0,
                    TotalBookings = found?.TotalBookings ?? 0
                };
            }).ToList();

            for (int i = 1; i < dailyBreakdown.Count; i++)
            {
                var prev = dailyBreakdown[i - 1].TotalRevenue;
                var curr = dailyBreakdown[i].TotalRevenue;
                dailyBreakdown[i].GrowthPercent = prev == 0
                    ? (curr > 0 ? 100 : 0)
                    : Math.Round((curr - prev) / prev * 100, 2);
            }

            // ── Monthly breakdown (tháng 1..12 năm hiện tại) ──
            var monthlyRaw = await allBookings
                .Where(b => b.CreatedAt.Year == now.Year)
                .GroupBy(b => b.CreatedAt.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    TotalRevenue = g.Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOnline = g.Where(b => b.PaymentMethod == 0).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOffline = g.Where(b => b.PaymentMethod == 1).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    TotalBookings = g.Count()
                })
                .ToListAsync();

            var monthlyBreakdown = Enumerable.Range(1, 12).Select(m =>
            {
                var found = monthlyRaw.FirstOrDefault(d => d.Month == m);
                return new MonthlyRevenueDto
                {
                    Month = m,
                    Label = $"{now.Year}-{m:D2}",
                    TotalRevenue = found?.TotalRevenue ?? 0,
                    RevenueOnline = found?.RevenueOnline ?? 0,
                    RevenueOffline = found?.RevenueOffline ?? 0,
                    TotalBookings = found?.TotalBookings ?? 0
                };
            }).ToList();

            for (int i = 1; i < monthlyBreakdown.Count; i++)
            {
                var prev = monthlyBreakdown[i - 1].TotalRevenue;
                var curr = monthlyBreakdown[i].TotalRevenue;
                monthlyBreakdown[i].GrowthPercent = prev == 0
                    ? (curr > 0 ? 100 : 0)
                    : Math.Round((curr - prev) / prev * 100, 2);
            }

            // ── Yearly breakdown (5 năm gần nhất) ──
            var fromYear = now.Year - 4;

            var yearlyRaw = await allBookings
                .Where(b => b.CreatedAt.Year >= fromYear)
                .GroupBy(b => b.CreatedAt.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    TotalRevenue = g.Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOnline = g.Where(b => b.PaymentMethod == 0).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOffline = g.Where(b => b.PaymentMethod == 1).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    TotalBookings = g.Count()
                })
                .ToListAsync();

            var yearlyBreakdown = Enumerable.Range(fromYear, 5).Select(y =>
            {
                var found = yearlyRaw.FirstOrDefault(d => d.Year == y);
                return new YearlyRevenueDto
                {
                    Year = y,
                    Label = y.ToString(),
                    TotalRevenue = found?.TotalRevenue ?? 0,
                    RevenueOnline = found?.RevenueOnline ?? 0,
                    RevenueOffline = found?.RevenueOffline ?? 0,
                    TotalBookings = found?.TotalBookings ?? 0
                };
            }).ToList();

            for (int i = 1; i < yearlyBreakdown.Count; i++)
            {
                var prev = yearlyBreakdown[i - 1].TotalRevenue;
                var curr = yearlyBreakdown[i].TotalRevenue;
                yearlyBreakdown[i].GrowthPercent = prev == 0
                    ? (curr > 0 ? 100 : 0)
                    : Math.Round((curr - prev) / prev * 100, 2);
            }

            return new DashboardSummaryDto
            {
                TotalRevenueToday = totalRevenueToday,
                TotalRevenueThisMonth = totalRevenueThisMonth,
                TotalRevenueThisYear = totalRevenueThisYear,
                TotalBookingsToday = totalBookingsToday,
                TotalBookingsThisMonth = totalBookingsThisMonth,
                TotalBookingsThisYear = totalBookingsThisYear,
                GrowthMonthPercent = growthMonth,
                GrowthYearPercent = growthYear,
                RevenueOnlineToday = revenueOnlineToday,
                RevenueOnlineThisMonth = revenueOnlineThisMonth,
                RevenueOnlineThisYear = revenueOnlineThisYear,
                RevenueOfflineToday = revenueOfflineToday,
                RevenueOfflineThisMonth = revenueOfflineThisMonth,
                RevenueOfflineThisYear = revenueOfflineThisYear,
                DailyBreakdown = dailyBreakdown,
                MonthlyBreakdown = monthlyBreakdown,
                YearlyBreakdown = yearlyBreakdown
            };
        }

        // ─── Doanh thu theo ngày trong tháng ─────────────────────────────────
        public async Task<IEnumerable<RevenueByPeriodDto>> GetRevenueByDayAsync(int year, int month)
        {
            var daysInMonth = DateTime.DaysInMonth(year, month);

            var data = await _context.Bookings
                .Where(b => !b.IsDeleted
                    && b.CreatedAt.Year == year
                    && b.CreatedAt.Month == month)
                .GroupBy(b => b.CreatedAt.Day)
                .Select(g => new
                {
                    Day = g.Key,
                    TotalRevenue = g.Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOnline = g.Where(b => b.PaymentMethod == 0).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOffline = g.Where(b => b.PaymentMethod == 1).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    TotalBookings = g.Count()
                })
                .ToListAsync();

            var result = Enumerable.Range(1, daysInMonth).Select(day =>
            {
                var found = data.FirstOrDefault(d => d.Day == day);
                return new RevenueByPeriodDto
                {
                    Label = $"{year}-{month:D2}-{day:D2}",
                    TotalRevenue = found?.TotalRevenue ?? 0,
                    RevenueOnline = found?.RevenueOnline ?? 0,
                    RevenueOffline = found?.RevenueOffline ?? 0,
                    TotalBookings = found?.TotalBookings ?? 0,
                    GrowthPercent = 0
                };
            }).ToList();

            for (int i = 1; i < result.Count; i++)
            {
                var prev = result[i - 1].TotalRevenue;
                var curr = result[i].TotalRevenue;
                result[i].GrowthPercent = prev == 0
                    ? (curr > 0 ? 100 : 0)
                    : Math.Round((curr - prev) / prev * 100, 2);
            }

            return result;
        }

        // ─── Doanh thu theo tháng trong năm ──────────────────────────────────
        public async Task<IEnumerable<RevenueByPeriodDto>> GetRevenueByMonthAsync(int year)
        {
            var data = await _context.Bookings
                .Where(b => !b.IsDeleted
                    && b.CreatedAt.Year == year)
                .GroupBy(b => b.CreatedAt.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    TotalRevenue = g.Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOnline = g.Where(b => b.PaymentMethod == 0).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOffline = g.Where(b => b.PaymentMethod == 1).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    TotalBookings = g.Count()
                })
                .ToListAsync();

            var result = Enumerable.Range(1, 12).Select(m =>
            {
                var found = data.FirstOrDefault(d => d.Month == m);
                return new RevenueByPeriodDto
                {
                    Label = $"{year}-{m:D2}",
                    TotalRevenue = found?.TotalRevenue ?? 0,
                    RevenueOnline = found?.RevenueOnline ?? 0,
                    RevenueOffline = found?.RevenueOffline ?? 0,
                    TotalBookings = found?.TotalBookings ?? 0
                };
            }).ToList();

            for (int i = 1; i < result.Count; i++)
            {
                var prev = result[i - 1].TotalRevenue;
                var curr = result[i].TotalRevenue;
                result[i].GrowthPercent = prev == 0
                    ? (curr > 0 ? 100 : 0)
                    : Math.Round((curr - prev) / prev * 100, 2);
            }

            return result;
        }

        // ─── Doanh thu theo năm ───────────────────────────────────────────────
        public async Task<IEnumerable<RevenueByPeriodDto>> GetRevenueByYearAsync(int lastNYears = 5)
        {
            var currentYear = DateTime.Now.Year;
            var fromYear = currentYear - lastNYears + 1;

            var data = await _context.Bookings
                .Where(b => !b.IsDeleted
                    && b.CreatedAt.Year >= fromYear)
                .GroupBy(b => b.CreatedAt.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    TotalRevenue = g.Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOnline = g.Where(b => b.PaymentMethod == 0).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    RevenueOffline = g.Where(b => b.PaymentMethod == 1).Sum(b => (decimal?)b.TotalPrice) ?? 0,
                    TotalBookings = g.Count()
                })
                .ToListAsync();

            var result = Enumerable.Range(fromYear, lastNYears).Select(y =>
            {
                var found = data.FirstOrDefault(d => d.Year == y);
                return new RevenueByPeriodDto
                {
                    Label = y.ToString(),
                    TotalRevenue = found?.TotalRevenue ?? 0,
                    RevenueOnline = found?.RevenueOnline ?? 0,
                    RevenueOffline = found?.RevenueOffline ?? 0,
                    TotalBookings = found?.TotalBookings ?? 0
                };
            }).ToList();

            for (int i = 1; i < result.Count; i++)
            {
                var prev = result[i - 1].TotalRevenue;
                var curr = result[i].TotalRevenue;
                result[i].GrowthPercent = prev == 0
                    ? (curr > 0 ? 100 : 0)
                    : Math.Round((curr - prev) / prev * 100, 2);
            }

            return result;
        }

        // ─── Top doanh nghiệp doanh thu cao nhất ─────────────────────────────
        public async Task<IEnumerable<TopBusinessDto>> GetTopBusinessByRevenueAsync(int year, int? month = null, int top = 3)
        {
            var query = _context.BookingDetails
                .Include(bd => bd.Booking)
                .Include(bd => bd.Business)
                .Where(bd => !bd.Booking.IsDeleted
                    && bd.Booking.CreatedAt.Year == year);

            if (month.HasValue)
                query = query.Where(bd => bd.Booking.CreatedAt.Month == month.Value);

            var grouped = await query
                .GroupBy(bd => new { bd.BusinessId, bd.Business.BusinessName, bd.Business.BusinessAvatar })
                .Select(g => new
                {
                    g.Key.BusinessId,
                    g.Key.BusinessName,
                    g.Key.BusinessAvatar,
                    TotalRevenue = g.Sum(bd => bd.SubTotal),
                    TotalBookings = g.Select(bd => bd.BookingId).Distinct().Count()
                })
                .OrderByDescending(g => g.TotalRevenue)
                .Take(top)
                .ToListAsync();

            return grouped.Select((g, index) => new TopBusinessDto
            {
                BusinessId = g.BusinessId,
                BusinessName = g.BusinessName,
                Avatar = g.BusinessAvatar,
                TotalRevenue = g.TotalRevenue,
                TotalBookings = g.TotalBookings,
                Rank = index + 1
            });
        }

        // ─── Top doanh nghiệp booking nhiều nhất ─────────────────────────────
        public async Task<IEnumerable<TopBusinessDto>> GetTopBusinessByBookingAsync(int year, int? month = null, int top = 3)
        {
            var query = _context.BookingDetails
                .Include(bd => bd.Booking)
                .Include(bd => bd.Business)
                .Where(bd => !bd.Booking.IsDeleted
                    && bd.Booking.CreatedAt.Year == year);

            if (month.HasValue)
                query = query.Where(bd => bd.Booking.CreatedAt.Month == month.Value);

            var grouped = await query
                .GroupBy(bd => new { bd.BusinessId, bd.Business.BusinessName, bd.Business.BusinessAvatar })
                .Select(g => new
                {
                    g.Key.BusinessId,
                    g.Key.BusinessName,
                    g.Key.BusinessAvatar,
                    TotalRevenue = g.Sum(bd => bd.SubTotal),
                    TotalBookings = g.Select(bd => bd.BookingId).Distinct().Count()
                })
                .OrderByDescending(g => g.TotalBookings)
                .Take(top)
                .ToListAsync();

            return grouped.Select((g, index) => new TopBusinessDto
            {
                BusinessId = g.BusinessId,
                BusinessName = g.BusinessName,
                Avatar = g.BusinessAvatar,
                TotalRevenue = g.TotalRevenue,
                TotalBookings = g.TotalBookings,
                Rank = index + 1
            });
        }

        // ─── Doanh thu theo loại dịch vụ ─────────────────────────────────────
        public async Task<IEnumerable<RevenueByServiceCategoryDto>> GetRevenueByCategoryAsync(int year, int? month = null)
        {
            var query = _context.BookingDetails
                .Include(bd => bd.Booking)
                .Include(bd => bd.ServiceOption)
                    .ThenInclude(so => so.Service)
                        .ThenInclude(s => s.ServiceCategory)
                .Where(bd => !bd.Booking.IsDeleted
                    && bd.Booking.CreatedAt.Year == year);

            if (month.HasValue)
                query = query.Where(bd => bd.Booking.CreatedAt.Month == month.Value);

            var grouped = await query
                .GroupBy(bd => new
                {
                    bd.ServiceOption.Service.ServiceCategoryId,
                    bd.ServiceOption.Service.ServiceCategory.CategoryName
                })
                .Select(g => new
                {
                    g.Key.ServiceCategoryId,
                    g.Key.CategoryName,
                    TotalRevenue = g.Sum(bd => bd.SubTotal),
                    TotalBookings = g.Select(bd => bd.BookingId).Distinct().Count()
                })
                .OrderByDescending(g => g.TotalRevenue)
                .ToListAsync();

            var totalRevenue = grouped.Sum(g => g.TotalRevenue);

            return grouped.Select(g => new RevenueByServiceCategoryDto
            {
                CategoryId = g.ServiceCategoryId,
                CategoryName = g.CategoryName,
                TotalRevenue = g.TotalRevenue,
                TotalBookings = g.TotalBookings,
                RevenuePercent = totalRevenue == 0 ? 0 :
                    Math.Round((double)g.TotalRevenue / (double)totalRevenue * 100, 2)
            });
        }
    }
}