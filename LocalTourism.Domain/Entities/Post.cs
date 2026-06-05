
using System.ComponentModel.DataAnnotations;
using BaseEntity = LocalTourism.Domain.Common.BaseEntity;
namespace LocalTourism.Domain.Entities
{
    public class Post : BaseEntity
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nội dung không được để trống")]
        public string Content { get; set; } = string.Empty;

        public string? PostImage { get; set; }

        [MaxLength(500)]
        public string? PostVideo { get; set; }

        public int LikeCount { get; set; } = 0;
        public int CommentCount { get; set; } = 0;
        public int? ProvinceId { get; set; }
        public int? DistrictId { get; set; }


        [MaxLength(500)]
        public string? FullAddress { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }


        public virtual User User { get; set; } = null!;

   
        public virtual ICollection<PostComment> PostComments { get; set; } = new List<PostComment>();
      public virtual ICollection<PostLike> PostLikes { get; set; } = new List<PostLike>();
    }
}