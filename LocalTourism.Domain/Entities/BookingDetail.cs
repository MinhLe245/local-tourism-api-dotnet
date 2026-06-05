using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.Entities
{
    public class BookingDetail
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int  OptionId { get; set; }

        public int BusinessId { get; set; }
        public virtual BusinessProfile Business { get; set; } = null!;
        public DateTime CheckinDate { get; set; }
        public DateTime? CheckoutDate { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; } // gia sau khi nhan voi so luong 

        public byte Status { get; set; } = 0;

        // noi voi booking 
        public virtual Booking Booking { get; set; } = null!;
        // 
        public virtual ServiceOption ServiceOption { get; set; } = null!;
        public virtual ServiceReview? ServiceReview { get; set; }

    }
}
