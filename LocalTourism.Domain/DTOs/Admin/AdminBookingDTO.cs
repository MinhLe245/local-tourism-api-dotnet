using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.DTOs.Admin
{
    public class AdminBookingStatisticDTO
    {
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public int WaitingPaymentBookings { get; set; }
        public int PaidBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int CancelledBookings { get; set; }
        public decimal TotalRevenue { get; set; }
    }
    public class AdminBookingListDTO
    {
        public int Id { get; set; }
        public string BookingCode { get; set; } = null!;

        public string? CustomerFullName { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }

        public decimal TotalPrice { get; set; }

        public byte Status { get; set; }
        public string StatusText { get; set; } = null!;

        public byte PaymentMethod { get; set; }
        public string PaymentMethodText { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}
