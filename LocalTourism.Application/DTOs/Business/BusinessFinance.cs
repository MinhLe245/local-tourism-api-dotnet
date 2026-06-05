namespace LocalTourism.Application.DTOs
{
    public class BusinessFinanceDTO
    {
        public int BusinessId { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal CompletedRevenue { get; set; }
        public decimal PendingRevenue { get; set; }
        public int TotalBookings { get; set; }
        public int CompletedBookings { get; set; }

        public List<BusinessBookingFinanceDTO> Bookings { get; set; } = new();
        public List<BusinessRevenueNotificationDTO> RevenueNotifications { get; set; } = new();
    }

    public class BusinessBookingFinanceDTO
    {
        public int BookingId { get; set; }
        public string BookingCode { get; set; } = string.Empty;
        public string? CustomerName { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal BusinessAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public byte BookingStatus { get; set; }
        public byte PaymentStatus { get; set; }
        public byte PaymentMethod { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BusinessRevenueNotificationDTO
    {
        public int BookingId { get; set; }
        public string BookingCode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }
}