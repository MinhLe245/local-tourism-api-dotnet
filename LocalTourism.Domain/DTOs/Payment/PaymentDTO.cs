namespace LocalTourism.Application.DTOs
{
    public class PaymentDTO
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int BusinessId { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal BusinessAmount { get; set; }

        public string? TransactionCode { get; set; }
        public byte PaymentMethod { get; set; } // 1: VNPay, 3: Bank Transfer...
        public byte PaymentType { get; set; }
        public byte Status { get; set; } // 0: Fail, 1: Success, 2: Pending

        public string? ResponseCode { get; set; }
        public string? Note { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}