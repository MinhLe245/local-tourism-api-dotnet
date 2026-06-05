namespace LocalTourism.Domain.DTOs.Admin
{
    public class AdminTransactionDTO
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public byte Type { get; set; }
        public string TypeName { get; set; } = null!; 
        public string Description { get; set; } = null!;
        public decimal BalanceAfter { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? TransactionCode { get; set; }


        public int? BusinessId { get; set; }
        public string? BusinessName { get; set; }

        public string? ServiceName { get; set; }
        public string? ServiceOptionName { get; set; }

        public int? BookingId { get; set; }
        public string? BookingCode { get; set; }
    }
}