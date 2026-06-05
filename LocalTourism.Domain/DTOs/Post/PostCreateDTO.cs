using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LocalTourism.Application.DTOs.Post
{
    public class PostCreateDTO
    {
        [Required(ErrorMessage = "Title không được để trống")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content không được để trống")]
        public string Content { get; set; } = string.Empty;
        public List<IFormFile> Files { get; set; } = new List<IFormFile>();

        public string? FullAddress { get; set; }
        public int? ProvinceId { get; set; }
        public int? DistrictId { get; set; }
    }
}