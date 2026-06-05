using System;
using System.ComponentModel.DataAnnotations;

namespace LocalTourism.Application.DTOs
{
    public class CreateServiceOptionDTO
    {
        [Required(ErrorMessage = "ServiceId là bắt buộc")]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "Tên tùy chọn dịch vụ không được để trống")]
        [MaxLength(255)]
        public string Name { get; set; } = null!;

        public int? MaxAudult { get; set; } = 2;

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng kho phải ít nhất là 1")]
        public int TotalInventory { get; set; } = 1;

        [Required(ErrorMessage = "Giá tiền là bắt buộc")]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(0, 100, ErrorMessage = "Giảm giá từ 0 đến 100%")]
        public int DiscountPercent { get; set; } = 0;

        public DateTime? Discountstart { get; set; }
        public DateTime? Discountend { get; set; }
    }
}