using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.DTOs.Booking
{
    public class BookingDTO
    {
        public int Id { get; set; }
        public string? BookingCode { get; set; }
        public int UserId { get; set; }
        public int CustomerId { get; set; }

        // Thông tin khách hàng
        public string? CustomerFullName { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }

        public decimal TotalPrice { get; set; }
        public byte Status { get; set; }
        public byte PaymentMethod { get; set; }
        public byte PaymentStatus { get; set; }
        public string? Note { get; set; }
        public bool IsReviewed { get; set; }

        // Danh sách chi tiết đi kèm
        public List<BookingDetailDTO> Details { get; set; } = new();

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
