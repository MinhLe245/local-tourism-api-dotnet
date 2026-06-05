using System.ComponentModel.DataAnnotations;

namespace LocalTourism.Application.DTOs
{
    public class CreatePaymentDTO
    {
        [Required(ErrorMessage = "BookingId là bắt buộc")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "UserId là bắt buộc")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "BusinessId là bắt buộc")]
        public int BusinessId { get; set; }

        [Range(1000, double.MaxValue, ErrorMessage = "Số tiền tối thiểu là 1,000đ")]
        public decimal TotalAmount { get; set; }

        public byte PaymentMethod { get; set; } // Bạn sẽ gửi 3 (Bank Transfer) từ Flutter
        public byte PaymentType { get; set; } = 1; // Mặc định là thanh toán (Pay)
        public byte Status { get; set; } = 2; // Mặc định là Pending (Chờ xác nhận)

        public string? Note { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
    }
}