using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.DTOs.ReviewService
{
    public class ReviewBookingInfoDTO
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = null!;
        public string? Thumbnail { get; set; }
        public string OptionName { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal SubTotal { get; set; }
        public DateTime StartDate { get; set; }
    }

    // DTO dùng để khách hàng gửi đánh giá lên
    public class CreateServiceReviewDTO
    {
        public int ServiceId { get; set; }
  
        public int BookingId { get; set; }
        [Range(1, 5)]
        public byte Rating { get; set; }
        public string? Title { get; set; }
        public string Content { get; set; } = null!;
        public string? ReplyContent { get; set; }
        public DateTime? RepliedAt { get; set; }
        public List<IFormFile>? Images { get; set; }
    }
    public class SubmitServiceReviewDTO
    {

        public int BookingDetailId { get; set; }

        [Range(1, 5)]
        public byte Rating { get; set; }

        public string? Title { get; set; }

        [Required]
        public string Content { get; set; } = null!;

        public List<IFormFile>? Images { get; set; }
    }
}
