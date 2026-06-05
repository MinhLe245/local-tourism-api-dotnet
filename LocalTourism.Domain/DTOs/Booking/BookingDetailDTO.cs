using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.DTOs.Booking
{
    public class BookingDetailDTO
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int ServiceId { get; set; }
        public int OptionId { get; set; }
        public int BusinessId { get; set; }
        public string? BusinessName { get; set; }
        public string? OptionName { get; set; }

        public DateTime CheckinDate { get; set; }
        public DateTime? CheckoutDate { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
        public byte Status { get; set; }
    }
}
