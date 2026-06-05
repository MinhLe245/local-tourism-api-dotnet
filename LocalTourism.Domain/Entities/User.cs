using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using LocalTourism.Domain.Common;
using Microsoft.EntityFrameworkCore.Query.Internal;
namespace LocalTourism.Domain.Entities
{
   
    public class User :BaseEntity
    {
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = null!;
        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = null!;

        [Required, MaxLength(10),MinLength(10)]
        [RegularExpression(@"^0\d{9}$")]
        public string Phone { get; set; } = null!;

        public byte Role {  get; set; }

        
        public virtual CustomerProfile? CustomerProfile { get; set; }
        public virtual BusinessProfile? BusinessProfile { get; set; }

        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
        public virtual ICollection<PostComment> PostComments { get; set; } =new List<PostComment>();
       public virtual ICollection<PostLike> PostLikes { get; set; } = new List<PostLike>();
       public virtual ICollection<ServiceReview> ServiceReviews { get; set; } = new List<ServiceReview>();
        public virtual ICollection<Place> Places { get; set; } = new List<Place>();

        public virtual ICollection<PlaceLike> PlaceLikes { get; set; } = new List<PlaceLike>();
    }
}



