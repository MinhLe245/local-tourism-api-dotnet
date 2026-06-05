public class CommissionReportDTO
{
    public int PaymentId { get; set; }
    public string? BookingCode { get; set; }
    public string? CustomerName { get; set; }
    public decimal TotalAmount { get; set; }      
    public decimal AdminCommission { get; set; }  
    public decimal BusinessAmount { get; set; }    
    public DateTime TransactionDate { get; set; }
}
public class BlockedServiceDTO
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;

    public int BusinessId { get; set; }
    public string BusinessName { get; set; } = string.Empty;

    public string CategoryName { get; set; } = "Chưa phân loại";

    public byte Status { get; set; }
    public bool IsDeleted { get; set; }

    public int TotalOptions { get; set; }
}