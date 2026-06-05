using LocalTourism.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LocalTourism.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public int BookingId { get; set; }
        public virtual Booking Booking { get; set; } = null!;

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public int BusinessId { get; set; }
        public virtual BusinessProfile Business { get; set; } = null!;

        public decimal TotalAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal BusinessAmount { get; set; }

        [MaxLength(100)]
        public string? TransactionCode { get; set; }

        public byte PaymentMethod { get; set; }
        public byte PaymentType { get; set; }


        [MaxLength(100)]
        public string? GatewayTransactionId { get; set; }

        [MaxLength(500)]
        public string? SecureHash { get; set; }

        public string? RawResponse { get; set; }

        [MaxLength(50)]
        public string? IpAddress { get; set; }

        public string? UserAgent { get; set; }

        [MaxLength(20)]
        public string? ResponseCode { get; set; }

        public string? Note { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        // Nếu muốn lưu lịch sử giao dịch Admin, hãy trỏ tới AdminTransaction
        public virtual ICollection<AdminTransaction> AdminTransactions { get; set; } = new List<AdminTransaction>();
        // trong baseenity : status -> 1: chờ tt, 2 tt thành công , 3: bị hủy thanh toán = lỗi 
    }
}