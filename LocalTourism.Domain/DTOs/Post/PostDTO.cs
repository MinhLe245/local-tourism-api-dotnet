using System;

namespace LocalTourism.Application.DTOs
{
    public class PostDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public byte UserRole { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserAvatar { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? PostImage { get; set; }
        public string? PostVideo { get; set; }
        public string? FullAddress { get; set; }
        public int? ProvinceId { get; set; }
        public int? DistrictId { get; set; }

        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public bool IsLikedByMe { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}