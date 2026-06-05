using LocalTourism.Domain.Common;
using LocalTourism.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Booking : BaseEntity
{
    public string BookingCode { get; set; } = null!;

    public int UserId { get; set; }
    [ForeignKey("UserId")]
    public virtual LocalTourism.Domain.Entities.User User { get; set; } = null!;

    public int CustomerId { get; set; }
    public virtual CustomerProfile CustomerProfile { get; set; } = null!;
    public string? CustomerFullName { get; set; }
    public string? CustomerEmail { get; set; }
    public string? CustomerPhone { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }
    public bool IsReminderSent { get; set; } = false;

    public DateTime? ReminderSentAt { get; set; }

    public new byte Status { get; set; } = 0; // 0: Chờ, 1: Booking đã được xác nhận , 2:Đang thực hiện , 3: Hoàn thành dịch vụ , 4 : hủy 
    public byte PaymentMethod { get; set; } = 1; // 0:Online, 1: Off     
    public byte PaymentStatus { get; set; } = 1; //  1: Khách đã trả nhưng chưa quyết toán, 2: Đã quyết toán cho business, 3: lỗi khác // ô này ko tính


    [MaxLength(255)]
    public string? Note { get; set; }

    public virtual ICollection<BookingDetail> Details { get; set; } = new HashSet<BookingDetail>();
    public virtual ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
}