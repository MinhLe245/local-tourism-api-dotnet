namespace LocalTourism.Domain.DTOs.Admin
{
    public class PayoutEligibleDTO
    {
        public int BookingId { get; set; }
        public string BookingCode { get; set; } = null!;
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = null!;

        // Thông tin tài khoản ngân hàng của Doanh nghiệp để Admin thực hiện chuyển khoản
        public string BusinessBankName { get; set; } = null!;
        public string BusinessAccountNumber { get; set; } = null!;
        public string BusinessAccountHolder { get; set; } = null!;

        public decimal TotalAmount { get; set; }    // Tổng tiền khách trả
        public decimal SystemFee { get; set; }     // Phí sàn Admin thu
        public decimal PayoutAmount { get; set; }   // Tiền thực tế Admin phải chuyển cho DN

        public DateTime CompletionDate { get; set; } // Ngày khách bấm hoàn thành (đã quá 3 ngày)
    }
}