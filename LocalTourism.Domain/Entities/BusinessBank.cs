using LocalTourism.Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;

namespace LocalTourism.Domain.Entities
{
    public class BusinessBank : BaseEntity
    {
        public int BusinessId { get; set; }

        // chọn ngân hàng
        [Required]
        [MaxLength(100)]
        public string BankName { get; set; } = null!;

        // số thẻ/số tài khoản dùng verify
        [Required]
        [MaxLength(30)]
        public string CardNumber { get; set; } = null!;

        // tên chủ thẻ in hoa không dấu
        [Required]
        [MaxLength(100)]
        [RegularExpression(@"^[A-Z ]+$", ErrorMessage = "Tên phải IN HOA, KHÔNG DẤU")]
        public string AccountHolder { get; set; } = null!;

        // ngay phat hanh 
        [Required]
        [MaxLength(5)]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$",
        ErrorMessage = "Định dạng phải là MM/YY, ví dụ 01/29")]
        public string RegisteredDate { get; set; } = null!;

        // OTP/mã xác nhận mô phỏng
        [MaxLength(10)]
        public string? VerificationCode { get; set; }

        public bool IsVerified { get; set; } = false;

        public DateTime? VerifiedAt { get; set; }

        public virtual BusinessProfile BusinessProfile { get; set; } = null!;
    }
}