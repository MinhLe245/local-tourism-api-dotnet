namespace LocalTourism.Application.DTOs
{
    public class PaymentUpdateStatusDTO
    {
        public int BookingId { get; set; }
        public string? TransactionCode { get; set; } // Mã giao dịch ngân hàng
        public string? ResponseCode { get; set; }    
        public byte Status { get; set; }             // 1: Success
    }
}