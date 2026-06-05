namespace LocalTourism.Application.DTOs
{
    public class VerifyBusinessBankDTO
    {
        public int BusinessId { get; set; }
        public string VerificationCode { get; set; } = null!;
    }
}