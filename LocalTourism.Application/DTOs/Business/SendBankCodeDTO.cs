using System.ComponentModel.DataAnnotations;

namespace LocalTourism.Application.DTOs
{
    public class SendBankCodeDTO
    {
        public int BusinessId { get; set; }
        public string BankName { get; set; } = null!;
        public string CardNumber { get; set; } = null!;
        public string AccountHolder { get; set; } = null!;
        [Required]
        [MaxLength(5)]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$",
               ErrorMessage = "Định dạng phải là MM/YY, ví dụ 01/29")]
        public string RegisteredDate { get; set; } = null!;
    }
}