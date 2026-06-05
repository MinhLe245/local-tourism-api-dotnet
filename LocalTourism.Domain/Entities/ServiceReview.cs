using LocalTourism.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LocalTourism.Domain.Entities
{
    public class ServiceReview: BaseEntity
    {
        public int ServiceId { get; set; }
        public virtual Service Service { get; set; } = null!;

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public int BookingId { get; set; } 
        public virtual Booking Booking { get; set; } = null!;

        // danh gia 
        [Range(1, 5)]
        public byte Rating { get; set; }
        public string? Title { get; set; }
        public string Content { get; set; } = null!;
        public string? ImageUrls { get; set; }

        // phan hoi doanh nghiep 
        public string? ReplyContent { get; set; }
        public DateTime? RepliedAt { get; set; }

        //hien thi 
        public bool IsHidden { get; set; } = false;
        public int UsefulCount { get; set; } = 0;

    }
}
