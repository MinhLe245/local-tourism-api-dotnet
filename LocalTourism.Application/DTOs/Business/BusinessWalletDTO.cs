namespace LocalTourism.Application.DTOs
{
    public class BusinessWalletDTO
    {
        public int Id { get; set; }
        public int BusinessId { get; set; }
        public decimal Commission { get; set; }
        public decimal UnpaidFees { get; set; }
        public decimal TotalRevenue { get; set; }
        public DateTime LastUpdate { get; set; }
    }
}