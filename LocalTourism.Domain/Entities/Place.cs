using LocalTourism.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace LocalTourism.Domain.Entities
{
    public class Place : BaseEntity
    {
        public int UserId { get; set; } 
        public virtual User User { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        [Required]
        [MaxLength(1000)]
        public string ImageUrl { get; set; } = string.Empty;

        public int TotalLikes { get; set; } = 0;

        public bool Status { get; set; } = true;

        public virtual ICollection<PlaceLike> PlaceLikes { get; set; }
            = new List<PlaceLike>();
    }
}