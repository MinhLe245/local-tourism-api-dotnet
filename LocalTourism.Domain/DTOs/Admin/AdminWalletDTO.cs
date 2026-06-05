namespace LocalTourism.Domain.DTOs.Admin
{
    public class AdminWalletDTO
    {
        // 1. Tổng tiền khách đã thanh toán (Admin đang giữ)
        public decimal TotalBalance { get; set; }

        // 2. Tổng nợ DN (Các đơn đã hoàn thành nhưng Admin chưa bấm nút trả tiền)
        public decimal TotalPendingPayout { get; set; }

        // 3. Phí dịch vụ Admin (Tiền hoa hồng thực tế Admin đã thu được)
        public decimal CommissionBalance { get; set; }

        // 4. Tổng tiền đã thực chi trả cho Doanh nghiệp từ trước tới nay
        public decimal TotalPaidOut { get; set; }

        // Thông tin tài khoản Admin (Dùng để nhận tiền/đối soát)
        public string BankName { get; set; } = null!;
        public string AccountNumber { get; set; } = null!;
        public string AccountHolder { get; set; } = null!;
    }
}