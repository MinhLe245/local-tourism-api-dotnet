
    // DTO tổng quan
    public class ResourceStatisticsDTO
    {
        // Tổng số
        public int TotalPosts { get; set; }
        public int TotalServices { get; set; }
        public int TotalReviews { get; set; }
        public int TotalPlaces { get; set; }
        public int TotalBookings { get; set; }

        // Booking nhanh
        public decimal TotalRevenue { get; set; }
        public double AverageRating { get; set; }
        public int HiddenReviews { get; set; }

        // Biểu đồ tròn: tổng quan tài nguyên
        public List<ChartItemDTO> ResourcePieChart { get; set; } = new();

        // Biểu đồ cột: tài nguyên theo tháng trong năm
        public List<MonthlyResourceDTO> MonthlyChart { get; set; } = new();

        // Biểu đồ trạng thái booking
        public List<BookingStatusDTO> BookingStatusChart { get; set; } = new();

        // Thống kê review nhanh
        public List<RatingDistributionDTO> RatingDistribution { get; set; } = new();
    }

    // DTO thống kê theo năm (endpoint riêng)
    public class YearlyResourceDTO
    {
        public int Year { get; set; }
        public int Posts { get; set; }
        public int Services { get; set; }
        public int Reviews { get; set; }
        public int Places { get; set; }
        public int Bookings { get; set; }
    }

    // Chart item chung (pie/bar)
    public class ChartItemDTO
    {
        public string Name { get; set; } = string.Empty;
        public int Value { get; set; }
    }

    // Tài nguyên theo từng tháng
    public class MonthlyResourceDTO
    {
        public int Month { get; set; }
        public int Posts { get; set; }
        public int Services { get; set; }
        public int Reviews { get; set; }
        public int Places { get; set; }
        public int Bookings { get; set; }
    }

    // Trạng thái booking
    public class BookingStatusDTO
    {
        public byte Status { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public int Total { get; set; }
    }

    // Phân phối sao review
    public class RatingDistributionDTO
    {
        public byte Star { get; set; }   // 1-5
        public int Count { get; set; }
    }
