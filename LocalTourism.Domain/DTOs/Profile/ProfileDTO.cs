using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.DTOs.Profile
{
    internal class ProfileDTO
    {
    }
    public class CustomerProfileResponse
    {
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string? Avatar { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public int TotalPosts { get; set; }
        public int TotalFollowing { get; set; }
    }

    public class BusinessProfileResponse
    {
        public string BusinessName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? BusinessAvatar { get; set; }
        public string? ImageGallery { get; set; }
        public int TotalServices { get; set; }
        public int TotalFollowers { get; set; }
    }
    public class BusinessUpdateDTO
    {
        [Required(ErrorMessage = "Tên doanh nghiệp không được để trống")]
        [MaxLength(255)]
        public string BusinessName { get; set; } = null!;

        [Required(ErrorMessage = "Địa chỉ không được để trống")]
        [MaxLength(500)]
        public string Address { get; set; } = null!;

        public string? Description { get; set; }

        public string? BusinessAvatar { get; set; }

        public string? ImageGallery { get; set; }

        public string? Video { get; set; }
    }
    public class CustomerUpdateDTO
    {
        [Required(ErrorMessage = "Họ tên không được để trống")]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [MaxLength(20)]
        public string Gender { get; set; } = null!;

        public string? Avatar { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [MaxLength(50)]
        public string? Address { get; set; }
    }
}
