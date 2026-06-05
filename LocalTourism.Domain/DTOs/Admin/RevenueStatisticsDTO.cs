using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.DTOs.Admin
{
    public class RevenueByPeriodDto
    {
        public string Label { get; set; } = null!;   // "2024-01-15" | "2024-01" | "2024"
        public decimal TotalRevenue { get; set; }
        public decimal RevenueOnline { get; set; }
        public decimal RevenueOffline { get; set; }
        public int TotalBookings { get; set; }
        public decimal GrowthPercent { get; set; }   // % so với kỳ trước
    }

    // ─── Top doanh nghiệp ────────────────────────────────────────────────────
    public class TopBusinessDto
    {
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = null!;
        public string? Avatar { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalBookings { get; set; }
        public int Rank { get; set; }
    }

    // ─── Doanh thu theo loại dịch vụ ─────────────────────────────────────────
    public class RevenueByServiceCategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public decimal TotalRevenue { get; set; }
        public int TotalBookings { get; set; }
        public double RevenuePercent { get; set; }   // % trên tổng doanh thu
    }

    // ─── Breakdown chi tiết ───────────────────────────────────────────────────
    public class DailyRevenueDto
    {
        public int Day { get; set; }                 // 1, 2 ... 31
        public string Label { get; set; } = null!;   // "2025-05-01"
        public decimal TotalRevenue { get; set; }
        public decimal RevenueOnline { get; set; }
        public decimal RevenueOffline { get; set; }
        public int TotalBookings { get; set; }
        public decimal GrowthPercent { get; set; }
    }

    public class MonthlyRevenueDto
    {
        public int Month { get; set; }               // 1 .. 12
        public string Label { get; set; } = null!;   // "2025-01"
        public decimal TotalRevenue { get; set; }
        public decimal RevenueOnline { get; set; }
        public decimal RevenueOffline { get; set; }
        public int TotalBookings { get; set; }
        public decimal GrowthPercent { get; set; }
    }

    public class YearlyRevenueDto
    {
        public int Year { get; set; }                // 2021, 2022 ...
        public string Label { get; set; } = null!;   // "2021"
        public decimal TotalRevenue { get; set; }
        public decimal RevenueOnline { get; set; }
        public decimal RevenueOffline { get; set; }
        public int TotalBookings { get; set; }
        public decimal GrowthPercent { get; set; }
    }

    // ─── Tổng quan dashboard ─────────────────────────────────────────────────
    public class DashboardSummaryDto
    {
        // ── Doanh thu tổng ──
        public decimal TotalRevenueToday { get; set; }
        public decimal TotalRevenueThisMonth { get; set; }
        public decimal TotalRevenueThisYear { get; set; }

        // ── Số booking ──
        public int TotalBookingsToday { get; set; }
        public int TotalBookingsThisMonth { get; set; }
        public int TotalBookingsThisYear { get; set; }

        // ── Tăng trưởng ──
        public decimal GrowthMonthPercent { get; set; }
        public decimal GrowthYearPercent { get; set; }

        // ── Online (PaymentMethod = 0) ──
        public decimal RevenueOnlineToday { get; set; }
        public decimal RevenueOnlineThisMonth { get; set; }
        public decimal RevenueOnlineThisYear { get; set; }

        // ── Offline / tiền mặt (PaymentMethod = 1) ──
        public decimal RevenueOfflineToday { get; set; }
        public decimal RevenueOfflineThisMonth { get; set; }
        public decimal RevenueOfflineThisYear { get; set; }

        // ── Breakdown chi tiết ──
        public List<DailyRevenueDto> DailyBreakdown { get; set; } = new();       // ngày 1..31 tháng hiện tại
        public List<MonthlyRevenueDto> MonthlyBreakdown { get; set; } = new();   // tháng 1..12 năm hiện tại
        public List<YearlyRevenueDto> YearlyBreakdown { get; set; } = new();     // 5 năm gần nhất
    }

    // ─── Query params ─────────────────────────────────────────────────────────
    public class StatisticsQueryDto
    {
        public int? Year { get; set; }
        public int? Month { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Top { get; set; } = 3;
    }
}