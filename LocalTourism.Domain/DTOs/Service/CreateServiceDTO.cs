using System.ComponentModel.DataAnnotations;

namespace LocalTourism.Application.DTOs
{
    public class CreateServiceDTO
    {
        [Required(ErrorMessage = "BusinessId là bắt buộc")]
        public int BusinessId { get; set; }

        [Required(ErrorMessage = "Tên dịch vụ không được để trống")]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;
        public int ServiceCategoryId { get; set; }



        [Required(ErrorMessage = "Địa chỉ là bắt buộc")]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        

        [MaxLength(500)]
        public string? VideoUrl { get; set; }

        public string? Image { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
        public byte PaymentMethod { get; set; } = 2;

        public bool Status { get; set; } = true;
    }
}